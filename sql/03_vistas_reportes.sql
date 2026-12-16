-- 1. Vista resumen por mercado: volumen, participación % y tasa de acogida vs no respuesta
CREATE OR REPLACE VIEW vw_resumen_mercados AS
SELECT
    nombre_mercado,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje_total,
    COUNT(*) FILTER (WHERE resultado = 'PROVEEDOR ACOGE') AS total_acogidos,
    ROUND(100.0 * COUNT(*) FILTER (WHERE resultado = 'PROVEEDOR ACOGE') / COUNT(*), 2) AS tasa_acogida_pct,
    COUNT(*) FILTER (WHERE resultado = 'PROVEEDOR NO RESPONDE') AS total_sin_respuesta,
    ROUND(100.0 * COUNT(*) FILTER (WHERE resultado = 'PROVEEDOR NO RESPONDE') / COUNT(*), 2) AS tasa_no_responde_pct
FROM reclamos_sernac
GROUP BY nombre_mercado
ORDER BY total_reclamos DESC;

-- 2. Vista resumen por resultado de gestión
CREATE OR REPLACE VIEW vw_resumen_resultados AS
SELECT
    resultado,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje_total
FROM reclamos_sernac
GROUP BY resultado
ORDER BY total_reclamos DESC;

-- 3. Vista resumen por región
CREATE OR REPLACE VIEW vw_resumen_regional AS
SELECT
    COALESCE(region_consumidor, 0) AS codigo_region,
    nombre_region_consumidor,
    COUNT(*) AS total_reclamos,
    ROUND(100.0 * COUNT(*) / SUM(COUNT(*)) OVER (), 2) AS porcentaje_total
FROM reclamos_sernac
GROUP BY region_consumidor, nombre_region_consumidor
ORDER BY total_reclamos DESC;