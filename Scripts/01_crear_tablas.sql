-- Crear tabla Proyectos
CREATE TABLE IF NOT EXISTS "Proyectos" (
    "Id" SERIAL PRIMARY KEY,
    "Nombre" VARCHAR(255) NOT NULL,
    "PresupuestoTotal" NUMERIC(18, 2) NOT NULL,
    "FechaCreacion" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Crear tabla Actividades
CREATE TABLE IF NOT EXISTS "Actividades" (
    "Id" SERIAL PRIMARY KEY,
    "IdProyecto" INTEGER NOT NULL,
    "Nombre" VARCHAR(255) NOT NULL,
    "PresupuestoTotal" NUMERIC(18, 2) NOT NULL,
    "ProgresoPlaneado" NUMERIC(5, 2) NOT NULL,
    "ProgresoActual" NUMERIC(5, 2) NOT NULL,
    "CostoReal" NUMERIC(18, 2) NOT NULL,
    FOREIGN KEY ("IdProyecto") REFERENCES "Proyectos"("Id") ON DELETE CASCADE
);

-- Crear índices
CREATE INDEX IF NOT EXISTS idx_actividades_proyecto ON "Actividades"("IdProyecto");
