# Dashboard EVM

Aplicacion fullstack para registrar el avance de las actividades de un proyecto y calcular automaticamente los indicadores de Valor Ganado (Earned Value Management): PV, EV, CV, SV, CPI, SPI, EAC y VAC, por actividad y consolidados por proyecto.

## Stack

- Backend: ASP.NET Core (.NET 10) con Entity Framework Core y PostgreSQL
- Frontend: Vue 3, TypeScript, Pinia y Chart.js, con Vite
- Pruebas: xUnit con WebApplicationFactory y base de datos en memoria
- Documentacion de la API: OpenAPI con Swagger UI

Se eligio este stack porque es el que mejor domina quien lo desarrolla; el detalle esta en AI_PROCESS.md.

## Requisitos

- .NET SDK 10
- Node.js 20 o superior
- PostgreSQL 14 o superior

## Base de datos

Crear la base y cargar el esquema:

```
psql -U postgres -c "CREATE DATABASE evm_dashboard;"
psql -U postgres -d evm_dashboard -f Scripts/01_crear_tablas.sql
psql -U postgres -d evm_dashboard -f Scripts/02_datos_ejemplo.sql
```

El segundo script es opcional y carga un proyecto con cuatro actividades para probar el panel. La cadena de conexion esta en `Backend/appsettings.json` (clave `DefaultConnection`); ajusta usuario y contrasena a tu instalacion.

## Ejecucion local

Backend, en `http://localhost:5000`:

```
cd Backend
dotnet run --urls "http://localhost:5000"
```

Frontend, en `http://localhost:5173` (el servidor de desarrollo redirige `/api` al backend):

```
cd Frontend
npm install
npm run dev
```

## Documentacion de la API

Con el backend en ejecucion: `http://localhost:5000/swagger-ui`. La especificacion en JSON esta en `http://localhost:5000/swagger/v1/swagger.json`.

## Endpoints

- `GET /api/proyectos`, `GET /api/proyectos/{id}`, `POST /api/proyectos`, `PUT /api/proyectos/{id}`, `DELETE /api/proyectos/{id}`
- `GET /api/proyectos/{idProyecto}/actividades`, `GET .../{id}`, `POST`, `PUT .../{id}`, `DELETE .../{id}`

Cada respuesta de proyecto y de actividad incluye los indicadores EVM y la interpretacion de CPI y SPI. Los errores de validacion devuelven 400 y los recursos inexistentes 404.

## Formulas

- PV = porcentaje planificado x BAC
- EV = porcentaje completado x BAC
- CV = EV - AC
- SV = EV - PV
- CPI = EV / AC
- SPI = EV / PV
- EAC = BAC / CPI
- VAC = BAC - EAC

Casos borde: si AC es cero el CPI no se puede calcular; si PV es cero no se calcula el SPI; si el CPI es cero o no existe, EAC y VAC no se calculan. En esos casos la API devuelve nulo y la interpretacion "Sin datos", en lugar de un cero que parezca un resultado. Los indicadores consolidados se calculan sobre los totales del proyecto, no promediando los de cada actividad.

## Pruebas

```
cd Pruebas/EVMBackend.Pruebas
dotnet test --collect:"XPlat Code Coverage"
```

Incluye pruebas unitarias de la logica de calculo, pruebas de los servicios y una prueba de integracion por endpoint que valida el contrato de respuesta, mas la disponibilidad de Swagger.

## Calidad de codigo

El frontend se revisa con ESLint (`npm run lint` dentro de `Frontend`), con la configuracion en `Frontend/eslint.config.js`. En el backend las constantes estan centralizadas en `Backend/Constantes` y la logica de negocio vive en `Backend/Servicios`; los controladores solo traducen resultados a codigos HTTP.

## Estructura

- `Backend/Modelos`, `Backend/Datos`: entidades y contexto de base de datos
- `Backend/Servicios`: calculo EVM y casos de uso
- `Backend/Controladores`, `Backend/DTOs`: contrato HTTP
- `Frontend/src`: componentes, vistas, almacen Pinia y cliente de la API
- `Pruebas`: proyecto de pruebas del backend
- `Scripts`: inicializacion de la base de datos

## Flujo de ramas

Gitflow: `main` es produccion, `develop` es integracion, cada funcionalidad vive en una rama `feature/*` que se integra a `develop`, y `release/*` prepara cada version antes de llegar a `main`.
