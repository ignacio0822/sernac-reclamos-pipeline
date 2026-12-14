@"
# Pipeline ETL y Análisis SQL: Reclamos SERNAC Chile (2011)

Proyecto de ingeniería y análisis de datos desarrollado en **C# (.NET)** y **PostgreSQL**, diseñado para extraer, limpiar y cargar de forma masiva **300.497 registros reales** de reclamos ingresados al Servicio Nacional del Consumidor (SERNAC) de Chile, habilitando consultas analíticas sobre mercados, motivos legales y tasas de resolución.

---

## Arquitectura del Proyecto

```text
[CSV Público SERNAC] ──▶ [Extract & Transform (C# / CsvHelper)] ──▶ [Bulk Load (Npgsql Binary COPY)] ──▶ [PostgreSQL 18.7] ──▶ [Análisis SQL]
   (Windows-1252)              (Limpieza y estandarización)               (Idempotente / Alto rendimiento)      (Esquema indexado)      (KPIs y calidad)
