-- 1. Top 10 mercados con mayor cantidad de reclamos y su porcentaje del total
SELECT
    nombre_mercado,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje_total
FROM reclamos_sernac
GROUP BY nombre_mercado
ORDER BY total_reclamos DESC
LIMIT 10;

-- 2. Distribución de resultados (acoge, no responde, etc.) con porcentaje
SELECT
    resultado,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje
FROM reclamos_sernac
GROUP BY resultado
ORDER BY total_reclamos DESC;

-- 3. Reclamos por región (ordenados de mayor a menor volumen)
SELECT
    region_consumidor,
    nombre_region_consumidor,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje_regional
FROM reclamos_sernac
GROUP BY region_consumidor, nombre_region_consumidor
ORDER BY total_reclamos DESC;

-- 4. Top 10 motivos legales / categorías más frecuentes
SELECT
    motivo_legal,
    categoria_motivo_legal,
    COUNT(*) AS total_reclamos
FROM reclamos_sernac
GROUP BY motivo_legal, categoria_motivo_legal
ORDER BY total_reclamos DESC
LIMIT 10;

-- 5. Auditoría de calidad de datos: cuánto pesa 'NO INFORMADO' en campos clave
SELECT
    COUNT(*) AS total_filas,
    COUNT(*) FILTER (WHERE comuna_consumidor = 'NO INFORMADO') AS comunas_sin_dato,
    COUNT(*) FILTER (WHERE region_consumidor IS NULL) AS regiones_nulas,
    COUNT(*) FILTER (WHERE tipo_producto = 'NO INFORMADO') AS productos_sin_dato,
    COUNT(*) FILTER (WHERE resultado = 'NO INFORMADO') AS resultados_sin_dato
FROM reclamos_sernac;
