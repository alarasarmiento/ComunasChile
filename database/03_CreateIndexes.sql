/* =============================================================================
   Script          : 03_CreateIndexes.sql
   Descripcion     : Indices para optimizar consultas de dominio y seguridad
   ============================================================================= */

USE ComunasChileDB;
GO

/* -----------------------------------------------------------------------------
   Indices sobre geo.Region
   ----------------------------------------------------------------------------- */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Region_Region' AND object_id = OBJECT_ID('geo.Region'))
    DROP INDEX UX_Region_Region ON geo.Region;
GO
CREATE UNIQUE NONCLUSTERED INDEX UX_Region_Region
    ON geo.Region (Region ASC)
    WHERE Activo = 1;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Region_Activo' AND object_id = OBJECT_ID('geo.Region'))
    DROP INDEX IX_Region_Activo ON geo.Region;
GO
CREATE NONCLUSTERED INDEX IX_Region_Activo
    ON geo.Region (Activo ASC)
    INCLUDE (Region, FechaCreacion);
GO

/* -----------------------------------------------------------------------------
   Indices sobre geo.Comuna
   ----------------------------------------------------------------------------- */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Comuna_IdRegion' AND object_id = OBJECT_ID('geo.Comuna'))
    DROP INDEX IX_Comuna_IdRegion ON geo.Comuna;
GO
CREATE NONCLUSTERED INDEX IX_Comuna_IdRegion
    ON geo.Comuna (IdRegion ASC, Activo ASC)
    INCLUDE (Comuna, InformacionAdicional);
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Comuna_Region_Comuna' AND object_id = OBJECT_ID('geo.Comuna'))
    DROP INDEX UX_Comuna_Region_Comuna ON geo.Comuna;
GO
CREATE UNIQUE NONCLUSTERED INDEX UX_Comuna_Region_Comuna
    ON geo.Comuna (IdRegion ASC, Comuna ASC)
    WHERE Activo = 1;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Comuna_Nombre' AND object_id = OBJECT_ID('geo.Comuna'))
    DROP INDEX IX_Comuna_Nombre ON geo.Comuna;
GO
CREATE NONCLUSTERED INDEX IX_Comuna_Nombre
    ON geo.Comuna (Comuna ASC)
    INCLUDE (IdRegion, Activo);
GO

/* -----------------------------------------------------------------------------
   Indices sobre sec.Usuario
   ----------------------------------------------------------------------------- */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Usuario_NombreUsuario' AND object_id = OBJECT_ID('sec.Usuario'))
    DROP INDEX UX_Usuario_NombreUsuario ON sec.Usuario;
GO
CREATE UNIQUE NONCLUSTERED INDEX UX_Usuario_NombreUsuario
    ON sec.Usuario (NombreUsuario ASC);
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Usuario_Email' AND object_id = OBJECT_ID('sec.Usuario'))
    DROP INDEX UX_Usuario_Email ON sec.Usuario;
GO
CREATE UNIQUE NONCLUSTERED INDEX UX_Usuario_Email
    ON sec.Usuario (Email ASC);
GO
