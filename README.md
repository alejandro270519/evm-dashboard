# EVM Dashboard - Gestión de Proyectos

Sistema de gestión de proyectos con cálculo automático de Valor Ganado (Earned Value Management).

## Stack Tecnológico

- **Backend**: ASP.NET Core 8
- **Frontend**: Vue 3 + TypeScript
- **Base de Datos**: PostgreSQL
- **Documentación**: OpenAPI/Swagger

## Instalación

### Backend
```bash
cd Backend
dotnet build
dotnet ef database update
dotnet run
```

### Frontend
```bash
cd Frontend
npm install
npm run dev
```

## Uso

Accede al dashboard en `http://localhost:5173`

La API estará disponible en `http://localhost:5000/api`

## Documentación API

Swagger UI: `http://localhost:5000/swagger-ui`

## Desarrollo

Sigue el flujo Gitflow:
- `main` → Producción
- `develop` → Integración
- `feature/*` → Nuevas funcionalidades
