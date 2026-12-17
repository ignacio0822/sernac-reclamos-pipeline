# Pipeline ETL y Análisis SQL: Reclamos SERNAC Chile (2011)

Proyecto de ingeniería y análisis de datos desarrollado en **C# (.NET)** y **PostgreSQL**, diseñado para extraer, limpiar y cargar de forma masiva **300.497 registros reales** de reclamos ingresados al Servicio Nacional del Consumidor (SERNAC) de Chile, habilitando vistas analíticas, exportación automatizada a JSON, pruebas unitarias con **xUnit**, integración continua (**GitHub Actions**) y un **dashboard web interactivo** publicado en **GitHub Pages**.

---

## Dashboard en Vivo

* **Vista interactiva:** https://ignacio0822.github.io/sernac-reclamos-pipeline/web/

Incluye KPIs principales, resumen ejecutivo escrito (con botón para copiar), gráficos interactivos con **Chart.js**, cambio entre modo claro y oscuro, tabla de mercados con filtro y tasas de gestión, auditoría de calidad de datos y exportación directa a CSV.

---

## Arquitectura del Proyecto

```text
[CSV Público SERNAC] ──▶ [Extract & Transform (C# / CsvHelper)] ──▶ [Bulk Load (Npgsql Binary COPY)] ──▶ [PostgreSQL 18.7] ──▶ [Vistas SQL & JSON] ──▶ [Dashboard Web]
   (Windows-1252)          (DataCleaner + limpieza/estándar)        (Idempotente / Alto rendimiento)     (Esquema indexado)      (ReportExporter)      (GitHub Pages)


---

### Bloque 2: Decisiones Técnicas, Stack y Estructura del Repositorio

```markdown
---

## Decisiones Técnicas Clave

* **Codificación de origen (`Windows-1252`):** Implementación de `CodePagesEncodingProvider` en .NET para preservar tildes y caracteres propios del español (`ñ`) presentes en fuentes gubernamentales chilenas.
* **Limpieza centralizada (`DataCleaner.cs`):** Separación de la lógica de estandarización de textos (`LimpiarTexto`) y parseo seguro de enteros (`ParsearEntero`) en una clase estática reutilizable y testeable.
* **Carga masiva de alto rendimiento (`COPY FROM STDIN`):** Uso de `NpgsqlBinaryImporter` en lugar de sentencias `INSERT` individuales, permitiendo ingestar más de 300.000 registros en segundos.
* **Idempotencia:** Limpieza controlada (`TRUNCATE TABLE ... RESTART IDENTITY`) previa a cada carga para garantizar ejecuciones reproducibles sin duplicidad de registros.
* **Gestión segura de credenciales:** Lectura de la contraseña de base de datos mediante la variable de entorno `SERNAC_PG_PASSWORD`, evitando la exposición de secretos en el control de versiones.
* **Optimización y vistas SQL:** Creación de índices sobre `region_consumidor`, `nombre_mercado` y `resultado`, además de vistas reutilizables (`vw_resumen_mercados`, `vw_resumen_resultados`, `vw_resumen_regional`).
* **Exportación analítica y calidad de datos (`ReportExporter.cs`):** Generación de `data/exports/dashboard_sernac_2011.json` con tasas de acogida/no respuesta y auditoría de completitud (`FILTER (WHERE ...)`).
* **Calidad y CI/CD (`xUnit` + GitHub Actions):** 14 pruebas unitarias automatizadas ejecutándose en cada `push` o `pull_request` hacia `main`.

---

## Stack Tecnológico

* **Lenguaje y Runtime:** C# / .NET (`CsvHelper`, `Npgsql`, `System.Text.Json`)
* **Base de Datos:** PostgreSQL 18.7 & pgAdmin 4
* **Pruebas y Automatización:** xUnit & GitHub Actions (`.github/workflows/ci.yml`)
* **Visualización Web:** HTML5, CSS3 (tema claro/oscuro), JavaScript Vanilla & Chart.js (desplegado en GitHub Pages)
* **Control de Versiones:** Git & GitHub
* **Fuente de Datos:** Datos Abiertos Gobierno de Chile — Base de Reclamos 2011 ingresados en SERNAC (300.497 registros, 9 atributos originales).

---

## Estructura del Repositorio

```text
sernac-reclamos-pipeline/
├── .github/workflows/ci.yml
├── data/exports/dashboard_sernac_2011.json
├── data/raw/
├── sql/
│   ├── 01_create_schema.sql
│   ├── 02_analisis_reclamos.sql
│   └── 03_vistas_reportes.sql
├── src/SernacReclamosPipeline/SernacEtl/
├── tests/SernacEtl.Tests/
├── web/index.html
├── .gitignore
└── README.md


---

### Bloque 3: Ejecución Local, Resultados y Autor

---

## Cómo Ejecutar el Proyecto Localmente

1. **Esquema y vistas en PostgreSQL (`sernac_reclamos`):**
   ```bash
   psql -U postgres -d sernac_reclamos -f sql/01_create_schema.sql
   psql -U postgres -d sernac_reclamos -f sql/03_vistas_reportes.sql


Variable de entorno en PowerShell:
[Environment]::SetEnvironmentVariable("SERNAC_PG_PASSWORD", "TU_CONTRASEÑA_POSTGRES", "User")


Ejecutar ETL o exportar solo el JSON:
dotnet run --project src/SernacReclamosPipeline/SernacEtl/SernacEtl.csproj
dotnet run --project src/SernacReclamosPipeline/SernacEtl/SernacEtl.csproj -- --export-only


Ejecutar pruebas unitarias:
dotnet test tests/SernacEtl.Tests/SernacEtl.Tests.csproj


Levantar dashboard local:
python -m http.server 8080
Luego abre http://localhost:8080/web/



## Resultados y Hallazgos Clave (2011)

### Top 5 Mercados con Mayor Volumen de Reclamos

| Mercado | Total Reclamos | Participación (%) |
| :--- | ---: | ---: |
| **FINANCIEROS** | 100.482 | 33,44 % |
| **TELECOMUNICACIONES** | 61.088 | 20,33 % |
| **LOCALES COMERCIALES** | 50.920 | 16,95 % |
| **SERVICIOS BÁSICOS** | 16.209 | 5,39 % |
| **TRANSPORTE** | 15.250 | 5,07 % |

### Distribución de Resultados de Gestión

| Resultado de Gestión | Total Reclamos | Participación (%) |
| :--- | ---: | ---: |
| **PROVEEDOR ACOGE** | 144.590 | 48,12 % |
| **PROVEEDOR NO ACOGE** | 52.488 | 17,47 % |
| **COLECTIVO** | 51.651 | 17,19 % |
| **PROVEEDOR NO RESPONDE** | 33.431 | 11,13 % |
| **DERIVADO** | 9.207 | 3,06 % |


Autor
Ignacio Arancibia

Analista Programador — INACAP

GitHub: @ignacio0822

