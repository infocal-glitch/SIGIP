# SIGIP — Sistema Integral de Gestión de Inventario Patrimonial

**Fase 1** de la construcción incremental del proyecto: base arquitectónica completa, funcional y lista para compilar, más un módulo end-to-end (**Instituciones**) como plantilla replicable para el resto de módulos.

## 1. Arquitectura

Clean Architecture en 4 capas + Blazor Web App como cliente:

```
SIGIP/
├── SIGIP.sln
└── src/
    ├── SIGIP.Domain          → Entidades, interfaces de repositorio (sin dependencias externas)
    ├── SIGIP.Application     → CQRS (MediatR), DTOs, Validators (FluentValidation), AutoMapper
    ├── SIGIP.Infrastructure  → EF Core, PostgreSQL, Identity, JWT, Repository/UnitOfWork
    ├── SIGIP.API             → ASP.NET Core 9 Web API, Controllers, Swagger, autenticación
    └── SIGIP.Web             → Blazor Web App (Interactive Server), Dashboard, Login
```

**Patrones implementados:** Repository Pattern, Unit of Work, CQRS, Dependency Injection, Fluent Validation, AutoMapper, JWT Authentication, Identity, Swagger. SignalR queda referenciado en `Program.cs` de la API listo para habilitar notificaciones en tiempo real en la Fase 2.

## 2. Qué incluye esta entrega

- **11 entidades de dominio** configurables (Institución, Sede, Área, Responsable, Cargo, Categoría, Subcategoría, Marca, Modelo, Estado, TipoBien) + **Bien** (entidad central del inventario) + **BitacoraEvento** (auditoría).
- **Soft-delete global** vía `AuditableEntity` + `HasQueryFilter`: ningún registro patrimonial se borra físicamente.
- **Módulo Instituciones 100% funcional**: Commands (Create/Update/Delete), Queries (GetAll/GetById), Validators, DTOs, AutoMapper, Repository, Controller REST completo con Swagger — úsalo como plantilla para replicar en Sedes, Áreas, Categorías, etc.
- **Autenticación JWT + Identity**: `AuthController` con login, `JwtTokenService` configurable por `appsettings.json` (clave, emisor, expiración — nada hardcodeado).
- **Blazor Web App**: `MainLayout` con sidebar de navegación a los 20 módulos del sistema, página de `Login` conectada al JWT vía `AuthApiService`, y `Dashboard` con KPIs y actividad reciente.
- **Diseño Dashboard Premium**: `sigip-theme.css` — dark mode, glassmorphism, neon blue, animaciones suaves, 100% responsive vía CSS Grid/Flexbox (sin Bootstrap).

## 3. Cómo ejecutar

### Requisitos
- .NET 9 SDK
- PostgreSQL 15+

### Pasos

```bash
# 1. Crear la base de datos
createdb sigip_db

# 2. Configurar la cadena de conexión y el JWT
# Editar src/SIGIP.API/appsettings.json (o usar dotnet user-secrets)

# 3. Restaurar dependencias
dotnet restore

# 4. Crear la migración inicial
cd src/SIGIP.API
dotnet ef migrations add InicialSIGIP -p ../SIGIP.Infrastructure -s .
dotnet ef database update -p ../SIGIP.Infrastructure -s .

# 5. Ejecutar la API (expone Swagger en /swagger)
dotnet run

# 6. En otra terminal, ejecutar el Blazor Web App
cd ../SIGIP.Web
dotnet run
```

> Nota: el proyecto `SIGIP.Infrastructure` necesita el paquete `Microsoft.EntityFrameworkCore.Design` (ya incluido) para poder generar migraciones desde `SIGIP.API` como *startup project*.

### Primer usuario administrador

Al iniciar la API por primera vez, `IdentitySeeder` crea automáticamente:
- Rol **Administrador** con todos los permisos del catálogo
- Usuario semilla: `admin@infocal.edu.bo` / `Sigip2026!`

Cambia esta contraseña de inmediato después del primer ingreso.

## 4. Roadmap de las siguientes fases

Cada fase entrega módulos completos y funcionales (Entity → Repository → CQRS → Controller → UI Blazor), replicando exactamente el patrón usado en Instituciones:

- **Fase 2** — Usuarios, Roles, Permisos (con seed inicial) + Sedes, Áreas, Responsables, Cargos, Categorías/Subcategorías, Marcas/Modelos, Estados, Tipos de Bienes (CRUDs de configuración).
- **Fase 3** — Módulo de Inventario (Bienes): alta/edición con fotos, generación de código QR, buscador inteligente, historial de cambios.
- **Fase 4** — Levantamiento Físico, Traslados, Préstamos, Bajas, Mantenimientos (con su Bitácora asociada).
- **Fase 5** — Reportes PDF/Excel, Dashboard con gráficos reales (datos agregados), notificaciones vía SignalR.
- **Fase 6** — Panel de IA: integración con OpenAI para generación de descripciones, detección de duplicados, resúmenes de reportes y sugerencia de categorías.
- **Fase 7** — Copias de seguridad, configuración general del sistema (logo, nombre, colores por institución), pulido final de UI/UX y despliegue.

## 5. Notas de diseño importantes

- **Cero datos fijos en el código.** Institución, Áreas, Categorías, Estados, etc. se administran 100% desde el sistema — el Tecnológico INFOCAL Sucre será simplemente el primer registro en la tabla `Instituciones`, no una constante del sistema.
- **Multi-institución por diseño.** La entidad `Bien` referencia `InstitucionId`, permitiendo que SIGIP opere para varias instituciones sobre la misma base de datos si se requiere en el futuro.
- El patrón CQRS + Repository usado en Instituciones es literalmente copiable para cada nuevo módulo: mismo esqueleto de carpetas (`Commands/`, `Queries/`, `Dtos/`, `Validators/`), mismo estilo de Handler.
