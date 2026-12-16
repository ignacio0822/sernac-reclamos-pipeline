using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Npgsql;
using NpgsqlTypes;
using SernacEtl;

// 1. Registrar codificación Windows-1252 para leer tildes y ñ de archivos públicos chilenos
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

// 2. Configuración segura de conexión (lee la contraseña desde Windows) y rutas
string pgPassword = Environment.GetEnvironmentVariable("SERNAC_PG_PASSWORD")
    ?? throw new InvalidOperationException("No se encontró la variable de entorno SERNAC_PG_PASSWORD.");

string connectionString = $"Host=localhost;Port=5432;Database=sernac_reclamos;Username=postgres;Password={pgPassword}";
const string csvPath = @"C:\Users\Ignacio Arancibia\OneDrive\Documentos\Proyectos\sernac-reclamos-pipeline\data\raw\reclamos_sernac_2011.csv";
const string exportJsonPath = @"C:\Users\Ignacio Arancibia\OneDrive\Documentos\Proyectos\sernac-reclamos-pipeline\data\exports\dashboard_sernac_2011.json";

bool soloExportar = args.Contains("--export-only", StringComparer.OrdinalIgnoreCase);

Console.WriteLine("=== INICIANDO PIPELINE ETL SERNAC 2011 ===");

try
{
    if (!soloExportar)
    {
        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"[ERROR] No se encontró el archivo en: {csvPath}");
            return;
        }

        // EXTRACT: Configurar lectura CSV con separador ';' y codificación Windows-1252
        var csvConfig = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,
            BadDataFound = null,
            MissingFieldFound = null
        };

        var registrosLimpios = new List<ReclamoSernac>();
        int filasLeidas = 0;

        using (var reader = new StreamReader(csvPath, Encoding.GetEncoding(1252)))
        using (var csv = new CsvReader(reader, csvConfig))
        {
            csv.Read();
            csv.ReadHeader();

            while (csv.Read())
            {
                filasLeidas++;

                // TRANSFORM: Limpieza y estandarización de campos
                var registro = new ReclamoSernac
                {
                    AnioRegistro = 2011,
                    ComunaConsumidor = LimpiarTexto(csv.GetField("COMUNA_CONSUMIDOR")),
                    RegionConsumidor = ParsearEntero(csv.GetField("REGION_CONSUMIDOR")),
                    NombreRegionConsumidor = LimpiarTexto(csv.GetField("NOMBRE_REGION_CONSUMIDOR")),
                    NombreMercado = LimpiarTexto(csv.GetField("NOMBRE_MERCADO")),
                    NombreCategoriaMercado = LimpiarTexto(csv.GetField("NOMBRE_CATEGORIA_MERCADO")),
                    TipoProducto = LimpiarTexto(csv.GetField("TIPO_PROD")),
                    MotivoLegal = LimpiarTexto(csv.GetField("MOTIVO_LEGAL")),
                    CategoriaMotivoLegal = LimpiarTexto(csv.GetField("CATEGORIA_ML")),
                    Resultado = LimpiarTexto(csv.GetField("RESULTADO"))
                };

                registrosLimpios.Add(registro);
            }
        }

        Console.WriteLine($"[EXTRACT & TRANSFORM] Filas leídas y limpiadas: {filasLeidas:N0}");

        // LOAD: Carga masiva en PostgreSQL usando COPY (alto rendimiento)
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        // Limpiar tabla antes de cargar para asegurar idempotencia
        await using (var truncateCmd = new NpgsqlCommand("TRUNCATE TABLE reclamos_sernac RESTART IDENTITY;", conn))
        {
            await truncateCmd.ExecuteNonQueryAsync();
        }

        const string copyCommand = @"
            COPY reclamos_sernac (
                anio_registro,
                comuna_consumidor,
                region_consumidor,
                nombre_region_consumidor,
                nombre_mercado,
                nombre_categoria_mercado,
                tipo_producto,
                motivo_legal,
                categoria_motivo_legal,
                resultado
            ) FROM STDIN (FORMAT BINARY)";

        await using (var writer = await conn.BeginBinaryImportAsync(copyCommand))
        {
            foreach (var item in registrosLimpios)
            {
                await writer.StartRowAsync();
                await writer.WriteAsync(item.AnioRegistro, NpgsqlDbType.Integer);
                await writer.WriteAsync(item.ComunaConsumidor, NpgsqlDbType.Varchar);

                if (item.RegionConsumidor.HasValue)
                    await writer.WriteAsync(item.RegionConsumidor.Value, NpgsqlDbType.Integer);
                else
                    await writer.WriteNullAsync();

                await writer.WriteAsync(item.NombreRegionConsumidor, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.NombreMercado, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.NombreCategoriaMercado, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.TipoProducto, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.MotivoLegal, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.CategoriaMotivoLegal, NpgsqlDbType.Varchar);
                await writer.WriteAsync(item.Resultado, NpgsqlDbType.Varchar);
            }

            await writer.CompleteAsync();
        }

        Console.WriteLine($"[LOAD] Carga masiva completada en PostgreSQL: {registrosLimpios.Count:N0} registros insertados.");
    }
    else
    {
        Console.WriteLine("[INFO] Modo --export-only activado: omitiendo lectura CSV y carga masiva.");
    }

    // EXPORT: Generar JSON desde las vistas SQL para el dashboard web
    await ReportExporter.ExportDashboardJsonAsync(connectionString, exportJsonPath);
    Console.WriteLine($"[EXPORT] JSON generado en: {exportJsonPath}");
    Console.WriteLine("=== PIPELINE FINALIZADO CON ÉXITO ===");
}
catch (Exception ex)
{
    Console.WriteLine($"[ERROR CRÍTICO] {ex.Message}");
}

// Funciones auxiliares de limpieza
static string LimpiarTexto(string? valor)
{
    if (string.IsNullOrWhiteSpace(valor))
        return "NO INFORMADO";

    return valor.Trim().ToUpperInvariant();
}

static int? ParsearEntero(string? valor)
{
    if (int.TryParse(valor?.Trim(), out int numero))
        return numero;

    return null;
}

// Modelo de datos
public class ReclamoSernac
{
    public int AnioRegistro { get; set; }
    public string ComunaConsumidor { get; set; } = string.Empty;
    public int? RegionConsumidor { get; set; }
    public string NombreRegionConsumidor { get; set; } = string.Empty;
    public string NombreMercado { get; set; } = string.Empty;
    public string NombreCategoriaMercado { get; set; } = string.Empty;
    public string TipoProducto { get; set; } = string.Empty;
    public string MotivoLegal { get; set; } = string.Empty;
    public string CategoriaMotivoLegal { get; set; } = string.Empty;
    public string Resultado { get; set; } = string.Empty;
}