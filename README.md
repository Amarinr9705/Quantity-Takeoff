# ConstruBudget

Sistema web para presupuestación de proyectos de construcción.

## Requisitos previos

| Herramienta | Versión | Para qué |
|-------------|---------|----------|
| **.NET SDK** | 8.0.x | Compilar y correr la API. El SDK (no solo el runtime) es obligatorio para `dotnet run`. |
| **SQL Server LocalDB** | 2019 o 2022 (v15/v16) | Motor de base de datos. La app conecta a la instancia `(localdb)\MSSQLLocalDB`. |
| **Node.js** | 20.19+ o 22.12+ | Compilar y correr el frontend (requerido por Vite 8). |

> [!IMPORTANT]
> La connection string del proyecto apunta a `(localdb)\MSSQLLocalDB`
> (ver `ConstruBudget.API/appsettings.json`). Por eso alcanza con **LocalDB**:
> NO hace falta instalar SQL Server completo (Express/Developer). LocalDB es un
> motor liviano que arranca bajo demanda y se apaga solo. La instancia
> `MSSQLLocalDB` solo existe en LocalDB 2014 o superior — las versiones 2012 (v11)
> NO sirven.

### Instalación de requisitos (Windows)

```powershell
# 1) .NET SDK 8
winget install Microsoft.DotNet.SDK.8

# 2) Node.js LTS (si no lo tenés)
winget install OpenJS.NodeJS.LTS
```

**3) SQL Server LocalDB.** No existe paquete winget para LocalDB solo. Se obtiene
con el instalador de SQL Server 2022 Express, pidiéndole únicamente el medio de
LocalDB:

```powershell
# Descargar el bootstrapper de SQL 2022 Express (~4 MB)
$exe = "$env:TEMP\SQL2022-SSEI-Expr.exe"
Invoke-WebRequest "https://download.microsoft.com/download/5/1/4/5145fe04-4d30-4b85-b0d1-39533663a2f1/SQL2022-SSEI-Expr.exe" -OutFile $exe -UseBasicParsing
# Si el link cambia, descargá "SQL Server 2022 Express" desde el sitio oficial:
# https://www.microsoft.com/en-us/download/details.aspx?id=104781

# Extraer SOLO el medio de LocalDB y luego instalar el .msi resultante
& $exe /Action=Download /MediaType=LocalDB /MediaPath="$env:TEMP\localdb" /Quiet
$msi = Get-ChildItem "$env:TEMP\localdb" -Recurse -Filter SqlLocalDB.msi | Select-Object -First 1
msiexec /i "$($msi.FullName)" /qn IACCEPTSQLLOCALDBLICENSETERMS=YES
```

Crear y arrancar la instancia que usa la app (la ruta `160` es SQL 2022; usá `150` si instalaste 2019):

```powershell
& "C:\Program Files\Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe" create MSSQLLocalDB
& "C:\Program Files\Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe" start MSSQLLocalDB
```

> Reabrí la terminal después de instalar el SDK para que tome el `PATH`.
> Verificá con `dotnet --list-sdks` (debe listar un `8.0.x`).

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

## Solución de problemas

| Error | Causa | Solución |
|-------|-------|----------|
| `A compatible .NET SDK was not found` / `Requested SDK version: 8.0.x` | No hay SDK instalado (quizás solo el runtime). | Instalar el .NET SDK 8 y reabrir la terminal. |
| `error: 52 - Unable to locate a Local Database Runtime installation` | LocalDB no está instalado. | Instalar LocalDB (ver paso 3 de requisitos). |
| La app no conecta aunque LocalDB está instalado | Solo tenés LocalDB 2012 (instancia `v11.0`), no `MSSQLLocalDB`. | Instalar LocalDB 2019/2022 y crear la instancia `MSSQLLocalDB`. |
| `Cannot open database "ConstruBudgetDb"` en el primer arranque | La instancia LocalDB no está iniciada. | `SqlLocalDB start MSSQLLocalDB` y volver a correr. |

## Estructura del proyecto

```
/
├── ConstruBudget.sln
├── global.json                    # Fija SDK a .NET 8
├── ConstruBudget.Domain/          # Entidades, interfaces, excepciones, modelos de resultado
├── ConstruBudget.DataAccess/      # DbContext, configuraciones EF Core, repositorios, seeder
├── ConstruBudget.API/             # Controllers, DTOs, validadores, middleware
└── construbudget-frontend/        # React + Vite + Tailwind CSS
```

## Arquitectura

### Backend — capas limpias

```
Requests → Controllers → Services → Repositories → Domain
               ↓
           AutoMapper → DTOs → Response
```

- **Domain**: núcleo puro sin dependencias externas. Define entidades, enums, interfaces de repositorios y servicios, modelos de resultado del presupuesto, e **implementa los servicios de negocio**.
- **DataAccess**: implementa repositorios con EF Core, configuraciones Fluent API, el seeder idempotente, y la auditoría centralizada (`CreatedAt`/`UpdatedAt` estampados en `SaveChanges`).
- **API**: controllers REST, DTOs, validación con FluentValidation y middleware de excepciones. Los controllers dependen **solo de servicios**, nunca de repositorios.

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
GET    /api/Projects                  Lista de proyectos
POST   /api/Projects                  Crear proyecto
GET    /api/Projects/{id}             Detalle del proyecto
PUT    /api/Projects/{id}             Actualizar proyecto
DELETE /api/Projects/{id}             Eliminar proyecto
GET    /api/Projects/{id}/activities  Actividades del proyecto
POST   /api/Projects/{id}/budget      Generar presupuesto
GET    /api/Projects/{id}/budget      Último presupuesto

GET    /api/ProjectActivities/{id}    Detalle de cantidad de obra
POST   /api/ProjectActivities         Agregar actividad a proyecto
PUT    /api/ProjectActivities/{id}    Actualizar cantidad/notas
DELETE /api/ProjectActivities/{id}    Quitar actividad

GET    /api/Materials                 Catálogo de materiales
GET    /api/Materials/{id}            Detalle de material
POST   /api/Materials                 Crear material
PUT    /api/Materials/{id}            Actualizar material
PUT    /api/Materials/{id}/price      Actualizar precio
DELETE /api/Materials/{id}            Eliminar material

GET    /api/Activities                Catálogo de actividades
GET    /api/Activities/{id}           Detalle de actividad
POST   /api/Activities                Crear actividad
PUT    /api/Activities/{id}           Actualizar actividad
DELETE /api/Activities/{id}           Eliminar actividad

GET    /api/Chapters                  Catálogo de capítulos
GET    /api/Chapters/{id}             Detalle de capítulo
POST   /api/Chapters                  Crear capítulo
PUT    /api/Chapters/{id}             Actualizar capítulo
DELETE /api/Chapters/{id}             Eliminar capítulo

GET    /api/Clients                   Lista de clientes
GET    /api/Clients/{id}              Detalle de cliente
POST   /api/Clients                   Crear cliente
PUT    /api/Clients/{id}              Actualizar cliente
DELETE /api/Clients/{id}              Eliminar cliente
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
