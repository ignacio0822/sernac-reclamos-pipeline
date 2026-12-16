# Pipeline ETL y Análisis SQL: Reclamos SERNAC Chile (2011)

Proyecto de ingeniería y análisis de datos desarrollado en **C# (.NET)** y **PostgreSQL**, diseñado para extraer, limpiar y cargar de forma masiva **300.497 registros reales** de reclamos ingresados al Servicio Nacional del Consumidor (SERNAC) de Chile, habilitando consultas analíticas sobre mercados, motivos legales y tasas de resolución.

---

## Arquitectura del Proyecto

```text
[CSV Público SERNAC] ──▶ [Extract & Transform (C# / CsvHelper)] ──▶ [Bulk Load (Npgsql Binary COPY)] ──▶ [PostgreSQL 18.7] ──▶ [Análisis SQL]
   (Windows-1252)              (Limpieza y estandarización)               (Idempotente / Alto rendimiento)      (Esquema indexado)      (KPIs y calidad)


   Decisiones Técnicas Clave
Codificación de origen (Windows-1252): Implementación de CodePagesEncodingProvider en .NET para preservar tildes y caracteres propios del español (ñ) presentes en fuentes gubernamentales chilenas.

Carga masiva de alto rendimiento (COPY FROM STDIN): Uso de NpgsqlBinaryImporter en lugar de sentencias INSERT individuales, permitiendo ingestar más de 300.000 registros en segundos.

Idempotencia: Limpieza controlada (TRUNCATE TABLE ... RESTART IDENTITY) previa a cada carga para garantizar ejecuciones reproducibles sin duplicidad de registros.

Gestión segura de credenciales: Lectura de la contraseña de base de datos mediante variables de entorno del sistema (SERNAC_PG_PASSWORD), evitando la exposición de secretos en el control de versiones.

Optimización de consultas: Creación de índices sobre region_consumidor, nombre_mercado y resultado para acelerar agrupaciones y filtros analíticos.




Stack Tecnológico
Lenguaje y Runtime: C# / .NET (CsvHelper, Npgsql, Dapper)

Base de Datos: PostgreSQL 18.7 & pgAdmin 4

Control de Versiones: Git & GitHub

Fuente de Datos: Datos Abiertos Gobierno de Chile — Base de Reclamos 2011 ingresados en SERNAC (300.497 registros, 9 atributos originales).



Estructura del Repositorio
Plaintext
sernac-reclamos-pipeline/
├── data/
│   └── raw/                     # Carpeta local para el dataset CSV (excluida de Git)
├── sql/
│   ├── 01_create_schema.sql     # DDL de tabla reclamos_sernac e índices de rendimiento
│   └── 02_analisis_reclamos.sql # Consultas analíticas (rankings, tasas de acogida y auditoría)
├── src/
│   └── SernacReclamosPipeline/
│       └── SernacEtl/           # Aplicación de consola C# con la lógica Extract, Transform & Load
├── .gitignore
└── README.md


Cómo Ejecutar el Proyecto Localmente
Prerrequisitos
.NET SDK instalado.

PostgreSQL (v15 o superior) en ejecución.

Dataset reclamos_sernac_2011.csv ubicado en data/raw/.



1. Crear la base de datos y el esquema
Crea una base de datos llamada sernac_reclamos en PostgreSQL y ejecuta el script DDL:

Bash
psql -U postgres -d sernac_reclamos -f sql/01_create_schema.sql
(También puedes ejecutar el contenido de sql/01_create_schema.sql directamente desde Query Tool en pgAdmin 4).



2. Configurar la variable de entorno
Define la contraseña de tu instancia local de PostgreSQL en una variable de entorno de usuario (en PowerShell):

PowerShell
[Environment]::SetEnvironmentVariable("SERNAC_PG_PASSWORD", "TU_CONTRASEÑA_POSTGRES", "User")
(Reinicia tu terminal o IDE para que reconozca la nueva variable).



3. Ejecutar el Pipeline ETL
Bash
dotnet run --project src/SernacReclamosPipeline/SernacEtl/SernacEtl.csproj
4. Ejecutar el Análisis SQL
Abre sql/02_analisis_reclamos.sql en pgAdmin 4 sobre la base sernac_reclamos para explorar:

Top 10 mercados con mayor volumen y participación porcentual (OVER()).

Distribución de resultados de gestión (PROVEEDOR ACOGE, PROVEEDOR NO RESPONDE, etc.).

Distribución geográfica por región (considerando la división administrativa vigente en 2011).

Ranking de motivos legales y categorías más frecuentes.

Auditoría de completitud y calidad de datos (FILTER (WHERE ...)).


---

## Resultados y Hallazgos Clave (2011)

Tras procesar e indexar los **300.497 registros** en PostgreSQL, las consultas analíticas (`sql/02_analisis_reclamos.sql`) revelan los siguientes patrones principales:

### Top 5 Mercados con Mayor Volumen de Reclamos
Tres sectores concentran más del **70 %** del total de reclamos registrados a nivel nacional:

| Mercado | Total Reclamos | Participación (%) |
| :--- | ---: | ---: |
| **FINANCIEROS** | 100.482 | 33,44 % |
| **TELECOMUNICACIONES** | 61.088 | 20,33 % |
| **LOCALES COMERCIALES** | 50.920 | 16,95 % |
| **SERVICIOS BÁSICOS** | 16.209 | 5,39 % |
| **TRANSPORTE** | 15.250 | 5,07 % |

### Distribución de Resultados de Gestión
Casi la mitad de los casos individuales fueron acogidos favorablemente por el proveedor, mientras que un **28,6 %** terminó sin acogida o sin respuesta:

| Resultado de Gestión | Total Reclamos | Participación (%) |
| :--- | ---: | ---: |
| **PROVEEDOR ACOGE** | 144.590 | 48,12 % |
| **PROVEEDOR NO ACOGE** | 52.488 | 17,47 % |
| **COLECTIVO** | 51.651 | 17,19 % |
| **PROVEEDOR NO RESPONDE** | 33.431 | 11,13 % |
| **DERIVADO** | 9.207 | 3,06 % |


Autor
Ignacio Arancibia

Estudiante de Analista Programador — INACAP

GitHub


4. Haz clic en el botón verde **Commit changes...** arriba a la derecha y confirma.
5. *(Opcional)* Para que tu carpeta local quede sincronizada con ese cambio de GitHub, corre en PowerShell:
   ```powershell
   git pull origin main
