# SIGT-Municipal · Backend API

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![EF Core 8](https://img.shields.io/badge/EF%20Core-8.0-512BD4)](https://learn.microsoft.com/ef/core)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-14%2B-336791)](https://www.postgresql.org/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D)](https://swagger.io/)

API REST para el **Sistema Integral de Gestión de Trámites Municipales (SIGT-Municipal)**.
Permite registrar, listar, consultar, editar y dar de baja solicitudes ciudadanas
(certificados de residencia, permisos de construcción, poda de árboles, reportes
de alumbrado público, baches, limpieza urbana, etc.), controlando su ciclo de
vida mediante una **máquina de estados** explícita.

---

## 🏛️ Arquitectura

**Clean Architecture en 4 proyectos .NET** con dependencias unidireccionales hacia el dominio:

```
SIGT-Municipal.Api/
├── SIGT.Municipal.Core/            → Dominio puro (sin EF, sin ASP.NET)
│   ├── Entities/                   Tramite, TramiteHistorial, Ciudadano, Usuario, AuditFields
│   ├── Enums/                      EstadoTramite, PrioridadTramite, TipoTramite, MessageType
│   ├── Exceptions/                 BusinessException, NotFoundException, ValidationException
│   ├── Helpers/                    TramiteStateMachine  ← reglas de transición
│   ├── Interfaces/                 IUnitOfWork, IGenericRepository, ITramiteRepository, IJwtService, etc.
│   ├── QueryFilters/               PaginationQueryFilter, TramiteQueryFilter
│   ├── Security/                   JwtOptions, PasswordPolicy
│   └── Entities/CustomEntities/    ApiResponse, ResponseGet, ResponsePost, ResponseGetPagination, Pagination, Message
│
├── SIGT.Municipal.Application/     → Casos de uso + DTOs
│   ├── Interfaces/                 ITramiteService, IAuthService, ICiudadanoService
│   ├── Services/                   TramiteService, AuthService, CiudadanoService
│   ├── Dtos/                       Tramite, Auth, Ciudadano
│   ├── Validators/                 FluentValidation (Tramite, Auth, Ciudadano)
│   ├── Mappings/                   TramiteMappingProfile (AutoMapper)
│   └── DependencyInjection/        ApplicationServiceRegistration
│
├── SIGT.Municipal.Infrastructure/ → EF Core + seguridad
│   ├── Context/                    AppDbContext
│   ├── Context/Core/               GenericRepository<T>, UnitOfWork
│   ├── Repositories/               TramiteRepository, TramiteHistorialRepository, CiudadanoRepository, UsuarioRepository
│   ├── Mapping/                    Configuraciones Fluent API
│   ├── Security/                   JwtService, PasswordHasher, CurrentUserService
│   ├── Services/                   DataSeeder
│   └── DependencyInjection/        AddInfrastructure()
│
├── SIGT.Municipal.Web/             → Capa de presentación
│   ├── Program.cs                  Bootstrap (DI, JWT, Swagger, CORS, seeder, pipeline)
│   ├── Controllers/                TramitesController, AuthController, CiudadanosController
│   ├── Filters/                    ValidationFilter, ApiExceptionFilter
│   ├── Middlewares/                ExceptionMiddleware
│   ├── Properties/launchSettings.json
│   └── appsettings.*.json
│
└── scripts/
    ├── database.sql                DDL + seed manual
    ├── clean-seed.sql              DROP de tablas (solo DEV)
    └── README.md
```

**Reglas de dependencia:** `Web → Infrastructure → Application → Core` (núcleo no conoce a nadie).

---

## 📦 Stack técnico

| Capa | Tecnología | Versión |
|---|---|---|
| Runtime | .NET | 8.0 |
| ORM | Entity Framework Core + Npgsql (PostgreSQL) | 8.0.x |
| Mapeo | AutoMapper | 13.x |
| Validación | FluentValidation | 11.x |
| Hashing | BCrypt.Net-Next | 4.x |
| Auth | JWT Bearer + Refresh Token (rotación) | 8.0 |
| API Docs | Swashbuckle (Swagger / OpenAPI 3) | 6.6 |

---

## 🚀 Ejecutar localmente

### Requisitos
- .NET 8 SDK
- PostgreSQL 14+
- (Opcional) pgAdmin / psql

### 1) Crear la base de datos

```sql
CREATE DATABASE sigt_municipal;
```

### 2) Configurar `appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=sigt_municipal;Username=postgres;Password=TU_PASSWORD"
  },
  "Jwt": {
    "Secret": "UNA_CLAVE_SECRETA_DE_AL_MENOS_32_CARACTERES_PARA_HS256",
    "Issuer": "SIGT.Municipal.Api",
    "Audience": "SIGT.Municipal.Client",
    "AccessTokenExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  }
}
```

> Para producción usá **user-secrets** o variables de entorno, nunca commitees la clave.

### 3) Levantar la API

```bash
cd SIGT-Municipal.Api
dotnet restore
dotnet build
dotnet run --project SIGT.Municipal.Web
```

Al iniciar, el `DataSeeder` crea:
- Usuarios: `admin` (rol Admin) y `funcionario` (rol Funcionario) con contraseña `Admin123!` / `Func123!`
- 3 ciudadanos y 3 trámites de ejemplo en distintos estados.

| Perfil | URL |
|---|---|
| http | `http://localhost:5182` |
| https | `https://localhost:7243` (default) |
| Swagger | `https://localhost:7243/swagger` |
| Health | `https://localhost:7243/api/health` |

> Si solo querés regenerar el seed: `POST https://localhost:7243/api/_dev/reset-seed` (Dev/Test).

---

## 🔁 Reglas de transición de estados (pieza clave)

Diagrama de flujo del trámite:

```
        ┌──────────────┐
        │  Registrado  │   ← estado inicial (al crear)
        └──────┬───────┘
               │
       ┌───────┴────────┐
       ▼                ▼
 ┌──────────┐     ┌───────────┐
 │Rechazado │     │En Revisión│
 └──────────┘     └─────┬─────┘
   (FINAL)              │
                  ┌─────┴──────┐
                  ▼            ▼
            ┌──────────┐  ┌──────────┐
            │Rechazado │  │En Proceso│
            └──────────┘  └─────┬────┘
              (FINAL)           │
                          ┌─────┴────┐
                          ▼          ▼
                    ┌──────────┐ ┌──────────┐
                    │Rechazado │ │ Resuelto │
                    └──────────┘ └──────────┘
                      (FINAL)     (FINAL)
```

**Tabla de transiciones válidas:**

| Estado actual | Estados permitidos | Estados finales |
|---|---|---|
| `Registrado` | `EnRevision`, `Rechazado` | — |
| `EnRevision` | `EnProceso`, `Rechazado` | — |
| `EnProceso` | `Resuelto`, `Rechazado` | — |
| `Resuelto` | *(ninguno)* | ✅ |
| `Rechazado` | *(ninguno)* | ✅ |

**Implementación:** la pieza `TramiteStateMachine` en `SIGT.Municipal.Core/Helpers/`
valida toda transición. Si se intenta un cambio inválido, se lanza `BusinessException`
y la API responde **400 BadRequest** con el mensaje:

```json
{
  "succeeded": false,
  "statusCode": 400,
  "messages": [{ "type": 3, "description": "Transición no permitida: 'Resuelto' → 'EnProceso'. ..." }]
}
```

**Reglas de negocio adicionales:**
- `Resuelto` y `Rechazado` son **estados terminales**: no se puede editar el trámite ni cambiar su estado.
- Todo cambio de estado se persiste en `tramites_historial` (auditoría).
- Al pasar a `Resuelto` o `Rechazado` se setea automáticamente `FechaResolucion`.

---

## 📚 Endpoints principales

### Auth (público)

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/auth/login` | Login (devuelve access + refresh token) |
| POST | `/api/auth/register` | Registro de funcionario |
| POST | `/api/auth/refresh` | Renovar access token |
| POST | `/api/auth/logout` | Revocar refresh token (auth) |
| GET  | `/api/auth/me` | Datos del usuario actual (auth) |

### Ciudadanos

| Método | Endpoint | Auth | Descripción |
|---|---|---|---|
| GET | `/api/ciudadanos` | opcional | Listado paginado + search |
| GET | `/api/ciudadanos/{id}` | opcional | Obtener por id |
| GET | `/api/ciudadanos/by-ci/{ci}` | opcional | Buscar por CI |
| POST | `/api/ciudadanos` | sí | Crear |
| PUT | `/api/ciudadanos/{id}` | sí | Actualizar |
| DELETE | `/api/ciudadanos/{id}` | sí | Soft delete |

### Trámites (pieza central)

| Método | Endpoint | Auth | Descripción |
|---|---|---|---|
| GET | `/api/tramites` | sí | Listado paginado + filtros (search, estado, prioridad, tipo, fechas, funcionario, ciudadano) |
| GET | `/api/tramites/{id}` | sí | Detalle con historial |
| POST | `/api/tramites` | sí | Crear trámite (estado = Registrado) |
| PUT | `/api/tramites/{id}` | sí | Actualizar (no permitido en estados finales) |
| DELETE | `/api/tramites/{id}` | sí | **Soft delete** |
| PATCH | `/api/tramites/{id}/status` | sí | Cambiar estado (valida máquina de estados) |
| PATCH | `/api/tramites/{id}/assign` | sí | Asignar funcionario responsable |
| GET | `/api/tramites/{id}/historial` | sí | Historial de cambios |
| GET | `/api/tramites/{id}/estados-permitidos` | sí | Próximos estados válidos desde el actual |
| GET | `/api/tramites/estadisticas` | opcional | KPIs para dashboard |

### Filtros disponibles en `GET /api/tramites`

| Parámetro | Tipo | Descripción |
|---|---|---|
| `search` | string | Busca en descripción, nombre del ciudadano y CI |
| `estado` | int | 1=Registrado, 2=EnRevisión, 3=EnProceso, 4=Resuelto, 5=Rechazado |
| `prioridad` | int | 1=Baja, 2=Media, 3=Alta |
| `tipo` | int | 1..99 (ver enum `TipoTramite`) |
| `fechaDesde` | datetime | Filtra por fecha de registro (>=) |
| `fechaHasta` | datetime | Filtra por fecha de registro (<=) |
| `funcionarioId` | int | Solo trámites asignados a este funcionario |
| `ciudadanoId` | int | Solo trámites del ciudadano |
| `pageNumber` | int | Default 1 |
| `pageSize` | int | Default 10 |
| `sortBy` | string | `fechaRegistro` (default) \| `id` \| `tipo` \| `estado` \| `prioridad` |
| `sortDirection` | string | `asc` \| `desc` (default `desc`) |
| `includeInactive` | bool | Incluir soft-deleted (default false) |

---

## 🧾 Formato de respuesta estándar

Todas las respuestas usan `ApiResponse<T>`:

```json
// Lectura exitosa
{
  "succeeded": true,
  "statusCode": 200,
  "data": { ... },
  "messages": [{ "type": 1, "description": "OK" }]
}

// Listado paginado
{
  "succeeded": true,
  "statusCode": 200,
  "data": [ ... ],
  "pagination": {
    "currentPage": 1, "totalPages": 5, "pageSize": 10,
    "totalRecords": 47, "hasPreviousPage": false, "hasNextPage": true,
    "nextPageNumber": 2, "previousPageNumber": null
  },
  "messages": [{ "type": 1, "description": "Listado obtenido" }]
}

// Error de validación / negocio
{
  "succeeded": false,
  "statusCode": 400,
  "messages": [
    { "type": 3, "description": "Descripcion: La descripción debe tener al menos 10 caracteres." }
  ]
}
```

`MessageType`: 1=Success, 2=Warning, 3=Error, 4=Info

---

## 🧪 Pruebas / colección Postman

- **Swagger UI:** `https://localhost:7243/swagger` (incluye esquema Bearer)
- **OpenAPI JSON:** `https://localhost:7243/swagger/v1/swagger.json`
- **Colección Postman:** `scripts/SIGT-Municipal.postman_collection.json`
  (incluye login automático, guardado de variable `{{accessToken}}` y ejemplos de los principales endpoints)

### Importar colección

1. Abrir Postman → **Import** → seleccionar `SIGT-Municipal.postman_collection.json`
2. Setear la variable de entorno `baseUrl` (ej: `https://localhost:7243`)
3. Ejecutar **Auth → Login** (con `admin` / `Admin123!`) → la collection guarda `accessToken`
4. Las requests autenticadas usan `Bearer {{accessToken}}` automáticamente

---

## 🛠️ Patrones aplicados

- ✅ Clean Architecture (4 capas) + Dependency Inversion
- ✅ Repository genérico + UnitOfWork + Repos específicos
- ✅ DTOs separados de entidades
- ✅ AutoMapper para mapeos declarativos
- ✅ FluentValidation ejecutada en services y controllers + ValidationFilter global
- ✅ ApiExceptionFilter + ExceptionMiddleware → respuestas uniformes
- ✅ JWT con Refresh Token rotativo + BCrypt para contraseñas
- ✅ Audit Fields automáticos (CreatedAt/UpdatedAt/CreatedBy/UpdatedBy)
- ✅ Máquina de estados explícita como helper de dominio testeable
- ✅ DataSeeder automático al startup
- ✅ Soft delete con flag `IsActive`
- ✅ CORS configurado para frontends (Angular)
- ✅ Swagger + Bearer auth + descripciones de endpoints

---

## 👤 Credenciales del seed (solo DEV)

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `funcionario` | `Func123!` | Funcionario |

> **En producción cambiar inmediatamente** y rotar el `Jwt:Secret`.

---

## 📦 Despliegue

### Opción 1 · Render.com (recomendado)
1. Crear **Web Service** desde el repo `SIGT-Municipal.Api`
2. Build: `dotnet publish -c Release -o ./publish`
3. Start: `cd publish && dotnet SIGT.Municipal.Web.dll`
4. Variables de entorno:
   - `ConnectionStrings__DefaultConnection`
   - `Jwt__Secret` (32+ chars)
   - `Jwt__Issuer`, `Jwt__Audience`
   - `Cors__Origins__0` = URL del frontend
5. Plan Free con auto-deploy desde GitHub.

### Opción 2 · Railway
Similar a Render. Conectar repo → Railway detecta .NET → setear env vars → deploy.

### Opción 3 · Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish SIGT.Municipal.Web -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "SIGT.Municipal.Web.dll"]
```

---

## 📄 Licencia

MIT — prueba técnica, Qhanati.
