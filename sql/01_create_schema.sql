DROP TABLE IF EXISTS reclamos_sernac;

CREATE TABLE reclamos_sernac (
    id SERIAL PRIMARY KEY,
    anio_registro INT NOT NULL DEFAULT 2011,
    comuna_consumidor VARCHAR(100),
    region_consumidor INT,
    nombre_region_consumidor VARCHAR(120),
    nombre_mercado VARCHAR(150),
    nombre_categoria_mercado VARCHAR(150),
    tipo_producto VARCHAR(200),
    motivo_legal VARCHAR(200),
    categoria_motivo_legal VARCHAR(200),
    resultado VARCHAR(120),
    fecha_carga TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_reclamos_region ON reclamos_sernac(region_consumidor);
CREATE INDEX idx_reclamos_mercado ON reclamos_sernac(nombre_mercado);
CREATE INDEX idx_reclamos_resultado ON reclamos_sernac(resultado);
