# Comunas de Chile · Solucion .NET 9

Solucion en 3 capas para consultar regiones y comunas de Chile y actualizar la
informacion adicional (superficie, poblacion, densidad) de cada comuna.

## Estructura

```
TAREA/
├── ComunasChile.sln
├── database/
│   ├── 01_CreateDatabase.sql        Crea la BD ComunasChileDB
│   ├── 02_CreateTables.sql          Tablas geo.Region, geo.Comuna, sec.Usuario
│   ├── 03_CreateIndexes.sql         Indices UNIQUE/NONCLUSTERED
│   ├── 04_StoredProcedures.sql      SPs CRUD; UPDATE via MERGE
│   └── 05_SeedData.sql              16 regiones + 17 comunas de muestra + admin
└── src/
    ├── ComunasChile.DataAccess/     DLL - Repositorios, SqlConnectionFactory
    ├── ComunasChile.Api/            Web API REST - JWT, Swagger, Serilog
    └── ComunasChile.Web/            Web MVC - Consume el API, UI Bootstrap 2026
```

## Requerimientos cubiertos

| Requerimiento | Como se implemento |
|---|---|
| 3 proyectos separados por capas | `ComunasChile.DataAccess` (dll), `ComunasChile.Api` (web api), `ComunasChile.Web` (mvc) |
| SQL Server 2012+ | Scripts en `database/`, colacion `Modern_Spanish_CI_AI` |
| 100% procedimientos almacenados | Toda operacion (list/get/save/delete) va por SPs |
| MERGE para actualizacion | `sp_Region_Guardar`, `sp_Comuna_Guardar`, `sp_Usuario_Guardar` |
| API JSON | `Consumes/Produces("application/json")` en todos los controllers |
| JWT · Autenticacion · Autorizacion | `JwtBearer` en API; cookies + sesion en Web; roles `Admin/User` |
| Control de excepciones | `ExceptionHandlingMiddleware` en Api y Web (ProblemDetails) |
| Registro de log | Serilog (consola + archivo rolling diario, `logs/`) |
| Validaciones | FluentValidation (API) + Data Annotations (MVC) |
| Configuracion | `appsettings.json` + `IOptions<T>` con `ValidateOnStart` |
| Patron Repositorio | `IRegionRepository`, `IComunaRepository`, `IUsuarioRepository` |
| Singleton | `SqlConnectionFactory`, `IPasswordHasher`, `IJwtTokenService` |
| Inyeccion de dependencias | En los 3 proyectos via `AddComunasChileDataAccess()` y `AddHttpClient<T>` |
| Bootstrap 5 · Responsive 2026 | Grid Bootstrap + CSS `wwwroot/css/site.css` con paleta oscura, font Instrument Sans/Inter, cards + tablas hairline |
| Indices | UNIQUE filtrados (por `Activo=1`), NONCLUSTERED con `INCLUDE` |

## Endpoints REST (`ComunasChile.Api`)

| Verbo | Ruta | Descripcion |
|---|---|---|
| POST | `/api/auth/login` | Devuelve `token` JWT |
| GET  | `/api/region` | Listado de regiones |
| GET  | `/api/region/{idRegion}` | Informacion de 1 region |
| GET  | `/api/region/{idRegion}/comuna` | Listado de comunas de la region |
| GET  | `/api/region/{idRegion}/comuna/{idComuna}` | Informacion de 1 comuna |
| POST | `/api/region/{idRegion}/comuna` | Actualiza (o crea) la comuna dada |

Todos los endpoints - salvo login - requieren `Authorization: Bearer <token>`.
Swagger UI disponible en `/swagger`.

## Ejecucion local

### 1. Base de datos
Ejecuta los scripts en orden (SSMS o `sqlcmd`):

```
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\01_CreateDatabase.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\02_CreateTables.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\03_CreateIndexes.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\04_StoredProcedures.sql
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database\05_SeedData.sql
```

Ajusta la conexion en `src/ComunasChile.Api/appsettings.json` (seccion `DataAccess:ConnectionString`).

### 2. Levantar API + Web con un solo comando

Desde la raiz del repositorio:

```
.\start.ps1
```

(o doble clic en `start.cmd`). El script:

1. Abre una ventana con el API en `http://localhost:5080` (Swagger en `/swagger`).
2. Espera a que `/health` responda 200.
3. Abre otra ventana con el Web en `http://localhost:5090`.

### 3. Alternativa: Visual Studio

Al abrir `ComunasChile.sln`, VS 2022 detecta el archivo `.slnLaunch` y ofrece
un perfil llamado **"API + Web"** que arranca ambos proyectos con F5.

Si prefieres configurarlo manualmente: click derecho en la solucion ->
Set Startup Projects -> Multiple startup projects -> `ComunasChile.Api`
y `ComunasChile.Web` en modo *Start*.

### 4. Alternativa: comandos manuales (dos terminales)

```
# Terminal 1
cd src\ComunasChile.Api
dotnet run

# Terminal 2 (una vez que el API responda)
cd src\ComunasChile.Web
dotnet run
```

## Credenciales de prueba

| Usuario | Contrasena | Rol |
|---|---|---|
| `admin` | `Admin.2026` | Admin |

El seed guarda el password con el prefijo `PLAINTEXT:` (solo bootstrap). El
`Pbkdf2PasswordHasher` acepta ambos formatos; al re-guardar el usuario desde la
aplicacion se re-hashea con PBKDF2-SHA256 (100000 iter, salt 16B).

## Notas de diseno UI

La interfaz sigue tendencias de dashboards 2026: paleta oscura calmada,
tipografia geometrica (Instrument Sans + Inter + JetBrains Mono), cards con
bordes hairline, gradientes muy sutiles, chips monoespaciados para metadatos y
micro-interacciones (hover elevado, borde acentuado electric-lime). Responsive
`xs` → `xxl` (Bootstrap 5.3 grid + CSS `clamp()`).
