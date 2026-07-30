/* =============================================================================
   Script          : 02_CreateTables.sql
   Descripcion     : Creacion de tablas y esquema del sistema
   ============================================================================= */

USE ComunasChileDB;
GO

/* -----------------------------------------------------------------------------
   Esquema para segregar objetos de dominio y de seguridad
   ----------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'geo')
    EXEC('CREATE SCHEMA geo AUTHORIZATION dbo');
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'sec')
    EXEC('CREATE SCHEMA sec AUTHORIZATION dbo');
GO

/* -----------------------------------------------------------------------------
   Tabla: geo.Region
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.Region', 'U') IS NOT NULL DROP TABLE geo.Region;
GO

CREATE TABLE geo.Region
(
    IdRegion        INT             IDENTITY(1,1) NOT NULL,
    Region          NVARCHAR(150)   NOT NULL,
    FechaCreacion   DATETIME2(0)    NOT NULL CONSTRAINT DF_Region_FechaCreacion   DEFAULT (SYSUTCDATETIME()),
    FechaActualiza  DATETIME2(0)    NULL,
    Activo          BIT             NOT NULL CONSTRAINT DF_Region_Activo          DEFAULT (1),
    CONSTRAINT PK_Region PRIMARY KEY CLUSTERED (IdRegion)
);
GO

/* -----------------------------------------------------------------------------
   Tabla: geo.Comuna
   InformacionAdicional almacena JSON: { "Superficie": 0.0, "Poblacion": 0, "Densidad": 0.0 }
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.Comuna', 'U') IS NOT NULL DROP TABLE geo.Comuna;
GO

CREATE TABLE geo.Comuna
(
    IdComuna              INT             IDENTITY(1,1) NOT NULL,
    IdRegion              INT             NOT NULL,
    Comuna                NVARCHAR(150)   NOT NULL,
    InformacionAdicional  NVARCHAR(MAX)   NULL,
    FechaCreacion         DATETIME2(0)    NOT NULL CONSTRAINT DF_Comuna_FechaCreacion   DEFAULT (SYSUTCDATETIME()),
    FechaActualiza        DATETIME2(0)    NULL,
    Activo                BIT             NOT NULL CONSTRAINT DF_Comuna_Activo          DEFAULT (1),
    CONSTRAINT PK_Comuna PRIMARY KEY CLUSTERED (IdComuna),
    CONSTRAINT FK_Comuna_Region FOREIGN KEY (IdRegion)
        REFERENCES geo.Region (IdRegion),
    CONSTRAINT CK_Comuna_InformacionAdicional
        CHECK (InformacionAdicional IS NULL OR ISJSON(InformacionAdicional) = 1)
);
GO

/* -----------------------------------------------------------------------------
   Tabla: sec.Usuario  (autenticacion JWT)
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('sec.Usuario', 'U') IS NOT NULL DROP TABLE sec.Usuario;
GO

CREATE TABLE sec.Usuario
(
    IdUsuario     INT             IDENTITY(1,1) NOT NULL,
    NombreUsuario NVARCHAR(80)    NOT NULL,
    NombreCompleto NVARCHAR(150)  NOT NULL,
    Email         NVARCHAR(150)   NOT NULL,
    PasswordHash  NVARCHAR(500)   NOT NULL,
    Rol           NVARCHAR(30)    NOT NULL CONSTRAINT DF_Usuario_Rol DEFAULT ('User'),
    Activo        BIT             NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT (1),
    FechaCreacion DATETIME2(0)    NOT NULL CONSTRAINT DF_Usuario_FechaCreacion DEFAULT (SYSUTCDATETIME()),
    UltimoLogin   DATETIME2(0)    NULL,
    CONSTRAINT PK_Usuario PRIMARY KEY CLUSTERED (IdUsuario)
);
GO
