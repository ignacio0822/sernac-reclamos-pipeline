using System.Text.Json;
using Npgsql;

namespace SernacEtl;

public static class ReportExporter
{
    public static async Task ExportDashboardJsonAsync(string connectionString, string outputPath)
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        var mercados = new List<object>();
        await using (var cmd = new NpgsqlCommand(@"
            SELECT nombre_mercado, total_reclamos, porcentaje_total,
                   total_acogidos, tasa_acogida_pct, total_sin_respuesta, tasa_no_responde_pct
            FROM vw_resumen_mercados
            LIMIT 10;", conn))
        await using (var reader = await cmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                mercados.Add(new
                {
                    mercado = reader.GetString(0),
                    totalReclamos = reader.GetInt64(1),
                    porcentajeTotal = reader.GetDecimal(2),
                    totalAcogidos = reader.GetInt64(3),
                    tasaAcogidaPct = reader.GetDecimal(4),
                    totalSinRespuesta = reader.GetInt64(5),
                    tasaNoRespondePct = reader.GetDecimal(6)
                });
            }
        }

        var resultados = new List<object>();
        await using (var cmd = new NpgsqlCommand(@"
            SELECT resultado, total_reclamos, porcentaje_total
            FROM vw_resumen_resultados;", conn))
        await using (var reader = await cmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
            {
                resultados.Add(new
                {
                    resultado = reader.GetString(0),
                    totalReclamos = reader.GetInt64(1),
                    porcentajeTotal = reader.GetDecimal(2)
                });
            }
        }

        object calidad;
        await using (var cmd = new NpgsqlCommand(@"
            SELECT
                COUNT(*) AS total_registros,
                COUNT(*) FILTER (WHERE region_consumidor IS NULL) AS sin_codigo_region,
                COUNT(*) FILTER (WHERE comuna_consumidor = 'NO INFORMADO') AS sin_comuna,
                COUNT(*) FILTER (WHERE motivo_legal = 'NO INFORMADO') AS sin_motivo_legal
            FROM reclamos_sernac;", conn))
        await using (var reader = await cmd.ExecuteReaderAsync())
        {
            await reader.ReadAsync();
            calidad = new
            {
                totalRegistros = reader.GetInt64(0),
                sinCodigoRegion = reader.GetInt64(1),
                sinComuna = reader.GetInt64(2),
                sinMotivoLegal = reader.GetInt64(3)
            };
        }

        var payload = new
        {
            dataset = "Base de Reclamos 2011 - SERNAC Chile",
            generadoEnUtc = DateTime.UtcNow,
            calidad,
            mercados,
            resultados
        };

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(outputPath, json);
    }
}