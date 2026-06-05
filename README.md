# ConstruBudget

Sistema web para presupuestación de proyectos de construcción.

## Requisitos previos

| Herramienta | Versión mínima |
|-------------|----------------|
| .NET SDK | 8.0.x |
| SQL Server LocalDB | Incluido en Visual Studio o instalable por separado |
| Node.js | 18+ |

## Levantar el backend (API)

```bash
# Desde la raíz del repositorio
cd ConstruBudget.API
dotnet run --launch-profile http
```

> La primera ejecución crea la base de datos `ConstruBudgetDb` en LocalDB,
> aplica todas las migraciones y siembra los datos de catálogo automáticamente.

- **Swagger UI:** http://localhost:5080/swagger
- **API base URL:** http://localhost:5080

## Levantar el frontend

```bash
# En otra terminal, desde la raíz del repositorio
cd construbudget-frontend
npm install
npm run dev
```

- **URL:** http://localhost:5173

## Estructura del proyecto

```
/
├── ConstruBudget.sln
├── global.json                    # Fija SDK a .NET 8
├── ConstruBudget.Domain/          # Entidades, interfaces, excepciones, modelos de resultado
├── ConstruBudget.DataAccess/      # DbContext, configuraciones EF Core, repositorios, seeder
├── ConstruBudget.API/             # Controllers, DTOs, validadores, servicios, middleware
└── construbudget-frontend/        # React + Vite + Tailwind CSS
```

## Arquitectura

### Backend — capas limpias

```
Requests → Controllers → Services / Repositories → Domain
               ↓
           AutoMapper → DTOs → Response
```

- **Domain**: núcleo puro sin dependencias externas. Define entidades, enums, interfaces de repositorios y servicios, y modelos de resultado del presupuesto.
- **DataAccess**: implementa repositorios con EF Core, configuraciones Fluent API, y el seeder idempotente.
- **API**: controllers REST, DTOs, validación con FluentValidation, servicios de dominio, middleware de excepciones.

### Frontend — por features

```
src/
├── api/           # Módulos de acceso a la API (axios)
├── components/    # Componentes compartidos (Navbar, Layout, Modal, ErrorAlert)
├── features/
│   ├── materials/ # Gestión de materiales y precios
│   └── projects/  # Listado, detalle, actividades y presupuesto
└── utils/         # Formateo de COP y fechas
```

## Entidades principales

| Entidad | Descripción |
|---------|-------------|
| `Chapter` | Capítulo de obra (Preliminares, Cimentación, …) |
| `Activity` | Actividad con rendimiento de materiales |
| `Material` | Material con precio unitario |
| `ActivityMaterial` | Rendimiento: cuánto material usa una actividad por unidad |
| `Client` | Cliente del proyecto |
| `Project` | Proyecto de construcción |
| `ProjectActivity` | Cantidad de obra: cuántas unidades de una actividad tiene el proyecto |
| `Budget` | Presupuesto calculado y persistido |

## Flujo de presupuestación

1. Se definen las **cantidades de obra** del proyecto (actividades + cantidad).
2. Se llama a `POST /api/Projects/{id}/budget`.
3. El `BudgetService` itera cada `ProjectActivity` → sus `ActivityMaterial` → calcula `qty × rendimiento × precio_unitario`.
4. Consolida materiales por id y devuelve el desglose completo en `BudgetResult`.
5. El total se persiste en la tabla `Budgets`.

## Endpoints principales

```
GET    /api/Projects                 Lista de proyectos
POST   /api/Projects                 Crear proyecto
GET    /api/Projects/{id}            Detalle del proyecto
PUT    /api/Projects/{id}            Actualizar proyecto
DELETE /api/Projects/{id}            Eliminar proyecto
GET    /api/Projects/{id}/activities Actividades del proyecto
POST   /api/Projects/{id}/budget     Generar presupuesto
GET    /api/Projects/{id}/budget     Último presupuesto

POST   /api/ProjectActivities        Agregar actividad a proyecto
PUT    /api/ProjectActivities/{id}   Actualizar cantidad/notas
DELETE /api/ProjectActivities/{id}   Quitar actividad

GET    /api/Materials                Catálogo de materiales
POST   /api/Materials                Crear material
PUT    /api/Materials/{id}/price     Actualizar precio

GET    /api/Activities               Catálogo de actividades
GET    /api/Chapters                 Catálogo de capítulos
GET    /api/Clients                  Lista de clientes
```

## Tecnologías

**Backend**
- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 (Code-First, SQL Server LocalDB)
- AutoMapper 15.1.3
- FluentValidation
- Swagger / Swashbuckle

**Frontend**
- React 19 + Vite 8
- Tailwind CSS v4
- Axios
- React Router v7
