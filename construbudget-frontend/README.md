# ConstruBudget — Frontend

Interfaz web de **ConstruBudget**, el sistema de presupuestación de proyectos de
construcción. Es una SPA (Single Page Application) construida con React que
consume la API REST del backend.

> Para levantar el proyecto completo (backend + base de datos + frontend), ver el
> [README principal](../README.md).

## Requisitos previos

| Herramienta | Versión | Para qué |
|-------------|---------|----------|
| **Node.js** | 20.19+ o 22.12+ | Requerido por Vite 8. |
| **Backend ConstruBudget** | — | La API debe estar corriendo en `http://localhost:5080`. |

## Levantar el frontend

```bash
npm install
npm run dev
```

- **URL:** http://localhost:5173

> Por defecto el frontend apunta a `http://localhost:5080`. Para usar otra URL,
> definí la variable de entorno `VITE_API_URL` (ver `src/api/client.js`).

## Scripts

| Comando | Qué hace |
|---------|----------|
| `npm run dev` | Servidor de desarrollo con recarga en caliente (HMR). |
| `npm run build` | Compila la versión de producción en `dist/`. |
| `npm run preview` | Sirve localmente el build de producción. |
| `npm run lint` | Corre ESLint sobre el proyecto. |

## Estructura

```
src/
├── main.jsx       # Punto de entrada: monta la app en el DOM
├── App.jsx        # Define las rutas (React Router)
│
├── api/           # Capa de comunicación con el backend (axios)
│   ├── client.js          # Instancia de axios con la baseURL de la API
│   └── *.js               # Una función por operación (getProjects, createClient, …)
│
├── features/      # Pantallas, organizadas por funcionalidad
│   ├── projects/          # Listado, detalle, actividades y presupuesto
│   └── materials/         # Gestión de materiales y precios
│
├── components/    # Componentes reutilizables sin lógica de datos
│   ├── Layout.jsx, Navbar.jsx
│   ├── Modal.jsx
│   └── ErrorAlert.jsx
│
└── utils/         # Helpers (formateo de COP y fechas)
```

## Arquitectura

El frontend separa responsabilidades en capas, igual que el backend:

- **`api/`** — aísla toda la comunicación HTTP. Las pantallas llaman a funciones
  como `getProjects()` y no conocen axios ni las URLs. Cambiar la dirección del
  backend o el cliente HTTP afecta a un solo archivo.
- **`features/`** — cada pantalla maneja su propio estado (con hooks de React),
  carga sus datos al montarse y gestiona estados de carga y error.
- **`components/`** — piezas presentacionales reutilizables (modal, alerta de
  error, layout) que reciben datos por props y no deciden nada.
- **`utils/`** — utilidades transversales como el formateo de moneda (COP) y fechas.

El manejo de estado es **local con hooks** (`useState`, `useEffect`): la app no
requiere un store global, así que no se incluye una librería de estado.

## Tecnologías

- **React 19** — librería de UI por componentes
- **Vite 8** — bundler y servidor de desarrollo
- **React Router 7** — navegación entre pantallas
- **Axios** — cliente HTTP hacia la API
- **Tailwind CSS 4** — estilos por utilidades
