INSERT INTO "Proyectos" ("Nombre", "PresupuestoTotal")
VALUES ('Sistema de Inventario', 100000);

INSERT INTO "Actividades" ("IdProyecto", "Nombre", "PresupuestoTotal", "ProgresoPlaneado", "ProgresoActual", "CostoReal")
SELECT p."Id", a."Nombre", a."PresupuestoTotal", a."ProgresoPlaneado", a."ProgresoActual", a."CostoReal"
FROM "Proyectos" p
CROSS JOIN (VALUES
    ('Analisis de requisitos', 20000, 100, 100, 18000),
    ('Diseno de base de datos', 25000, 80, 70, 24000),
    ('Desarrollo backend', 35000, 50, 40, 16000),
    ('Desarrollo frontend', 20000, 20, 10, 3000)
) AS a("Nombre", "PresupuestoTotal", "ProgresoPlaneado", "ProgresoActual", "CostoReal")
WHERE p."Nombre" = 'Sistema de Inventario';
