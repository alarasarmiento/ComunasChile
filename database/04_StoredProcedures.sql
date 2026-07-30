/* =============================================================================
   Script          : 04_StoredProcedures.sql
   Descripcion     : Procedimientos almacenados CRUD.
                     Toda actualizacion se realiza mediante instruccion MERGE.
   ============================================================================= */

USE ComunasChileDB;
GO

/* =============================================================================
   REGIONES
   ============================================================================= */

/* -----------------------------------------------------------------------------
   sp_Region_Listar : Lista todas las regiones activas
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Region_Listar', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Region_Listar;
GO
CREATE PROCEDURE geo.sp_Region_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  R.IdRegion,
            R.Region,
            R.FechaCreacion,
            R.FechaActualiza,
            R.Activo,
            CantidadComunas = (
                SELECT COUNT(1)
                FROM geo.Comuna C
                WHERE C.IdRegion = R.IdRegion
                  AND C.Activo = 1
            )
    FROM    geo.Region R
    WHERE   R.Activo = 1
    ORDER BY R.Region ASC;
END
GO

/* -----------------------------------------------------------------------------
   sp_Region_Obtener : Obtiene la informacion de una region por Id
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Region_Obtener', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Region_Obtener;
GO
CREATE PROCEDURE geo.sp_Region_Obtener
    @IdRegion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  R.IdRegion,
            R.Region,
            R.FechaCreacion,
            R.FechaActualiza,
            R.Activo,
            CantidadComunas = (
                SELECT COUNT(1)
                FROM geo.Comuna C
                WHERE C.IdRegion = R.IdRegion
                  AND C.Activo = 1
            )
    FROM    geo.Region R
    WHERE   R.IdRegion = @IdRegion
      AND   R.Activo = 1;
END
GO

/* -----------------------------------------------------------------------------
   sp_Region_Guardar : Inserta o actualiza una region (MERGE).
                       Si @IdRegion IS NULL o 0 -> INSERT.
                       Si @IdRegion existe       -> UPDATE.
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Region_Guardar', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Region_Guardar;
GO
CREATE PROCEDURE geo.sp_Region_Guardar
    @IdRegion  INT           = NULL,
    @Region    NVARCHAR(150),
    @Activo    BIT           = 1,
    @IdSalida  INT           OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Salida TABLE (IdRegion INT, Accion NVARCHAR(10));

    BEGIN TRY
        BEGIN TRANSACTION;

        ;WITH Origen AS (
            SELECT  IdRegion = ISNULL(@IdRegion, 0),
                    Region   = @Region,
                    Activo   = @Activo
        )
        MERGE geo.Region AS Destino
        USING Origen ON Destino.IdRegion = Origen.IdRegion
        WHEN MATCHED THEN
            UPDATE SET  Destino.Region         = Origen.Region,
                        Destino.Activo         = Origen.Activo,
                        Destino.FechaActualiza = SYSUTCDATETIME()
        WHEN NOT MATCHED BY TARGET THEN
            INSERT (Region, Activo, FechaCreacion)
            VALUES (Origen.Region, Origen.Activo, SYSUTCDATETIME())
        OUTPUT INSERTED.IdRegion, $action INTO @Salida (IdRegion, Accion);

        SELECT TOP 1 @IdSalida = IdRegion FROM @Salida;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

/* -----------------------------------------------------------------------------
   sp_Region_Eliminar : Borrado logico
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Region_Eliminar', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Region_Eliminar;
GO
CREATE PROCEDURE geo.sp_Region_Eliminar
    @IdRegion INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  geo.Region
    SET     Activo         = 0,
            FechaActualiza = SYSUTCDATETIME()
    WHERE   IdRegion = @IdRegion;
END
GO

/* =============================================================================
   COMUNAS
   ============================================================================= */

/* -----------------------------------------------------------------------------
   sp_Comuna_ListarPorRegion : Lista comunas de una region especifica
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Comuna_ListarPorRegion', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Comuna_ListarPorRegion;
GO
CREATE PROCEDURE geo.sp_Comuna_ListarPorRegion
    @IdRegion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  C.IdComuna,
            C.IdRegion,
            R.Region,
            C.Comuna,
            C.InformacionAdicional,
            C.FechaCreacion,
            C.FechaActualiza,
            C.Activo
    FROM    geo.Comuna C
    INNER JOIN geo.Region R ON R.IdRegion = C.IdRegion
    WHERE   C.IdRegion = @IdRegion
      AND   C.Activo = 1
    ORDER BY C.Comuna ASC;
END
GO

/* -----------------------------------------------------------------------------
   sp_Comuna_Obtener : Obtiene la informacion de una comuna
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Comuna_Obtener', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Comuna_Obtener;
GO
CREATE PROCEDURE geo.sp_Comuna_Obtener
    @IdRegion INT,
    @IdComuna INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  C.IdComuna,
            C.IdRegion,
            R.Region,
            C.Comuna,
            C.InformacionAdicional,
            C.FechaCreacion,
            C.FechaActualiza,
            C.Activo
    FROM    geo.Comuna C
    INNER JOIN geo.Region R ON R.IdRegion = C.IdRegion
    WHERE   C.IdComuna = @IdComuna
      AND   C.IdRegion = @IdRegion
      AND   C.Activo = 1;
END
GO

/* -----------------------------------------------------------------------------
   sp_Comuna_Guardar : Insert o Update de una comuna via MERGE.
                       Actualizaciones y creaciones se manejan en una sola
                       instruccion segun el requerimiento.
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Comuna_Guardar', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Comuna_Guardar;
GO
CREATE PROCEDURE geo.sp_Comuna_Guardar
    @IdComuna              INT           = NULL,
    @IdRegion              INT,
    @Comuna                NVARCHAR(150),
    @InformacionAdicional  NVARCHAR(MAX) = NULL,
    @Activo                BIT           = 1,
    @IdSalida              INT           OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @InformacionAdicional IS NOT NULL AND ISJSON(@InformacionAdicional) = 0
    BEGIN
        THROW 50010, 'InformacionAdicional no es un JSON valido.', 1;
    END

    IF NOT EXISTS (SELECT 1 FROM geo.Region WHERE IdRegion = @IdRegion AND Activo = 1)
    BEGIN
        THROW 50011, 'La region indicada no existe o no esta activa.', 1;
    END

    DECLARE @Salida TABLE (IdComuna INT, Accion NVARCHAR(10));

    BEGIN TRY
        BEGIN TRANSACTION;

        ;WITH Origen AS (
            SELECT  IdComuna             = ISNULL(@IdComuna, 0),
                    IdRegion             = @IdRegion,
                    Comuna               = @Comuna,
                    InformacionAdicional = @InformacionAdicional,
                    Activo               = @Activo
        )
        MERGE geo.Comuna AS Destino
        USING Origen ON Destino.IdComuna = Origen.IdComuna
        WHEN MATCHED THEN
            UPDATE SET  Destino.IdRegion             = Origen.IdRegion,
                        Destino.Comuna               = Origen.Comuna,
                        Destino.InformacionAdicional = Origen.InformacionAdicional,
                        Destino.Activo               = Origen.Activo,
                        Destino.FechaActualiza       = SYSUTCDATETIME()
        WHEN NOT MATCHED BY TARGET THEN
            INSERT (IdRegion, Comuna, InformacionAdicional, Activo, FechaCreacion)
            VALUES (Origen.IdRegion, Origen.Comuna, Origen.InformacionAdicional, Origen.Activo, SYSUTCDATETIME())
        OUTPUT INSERTED.IdComuna, $action INTO @Salida (IdComuna, Accion);

        SELECT TOP 1 @IdSalida = IdComuna FROM @Salida;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

/* -----------------------------------------------------------------------------
   sp_Comuna_Eliminar : Borrado logico
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('geo.sp_Comuna_Eliminar', 'P') IS NOT NULL DROP PROCEDURE geo.sp_Comuna_Eliminar;
GO
CREATE PROCEDURE geo.sp_Comuna_Eliminar
    @IdComuna INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE  geo.Comuna
    SET     Activo         = 0,
            FechaActualiza = SYSUTCDATETIME()
    WHERE   IdComuna = @IdComuna;
END
GO

/* =============================================================================
   USUARIOS
   ============================================================================= */

/* -----------------------------------------------------------------------------
   sp_Usuario_ObtenerPorCredencial : Retorna un usuario a partir del nombre
                                     de usuario (el hash se valida en la app).
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('sec.sp_Usuario_ObtenerPorCredencial', 'P') IS NOT NULL DROP PROCEDURE sec.sp_Usuario_ObtenerPorCredencial;
GO
CREATE PROCEDURE sec.sp_Usuario_ObtenerPorCredencial
    @NombreUsuario NVARCHAR(80)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  IdUsuario,
            NombreUsuario,
            NombreCompleto,
            Email,
            PasswordHash,
            Rol,
            Activo,
            FechaCreacion,
            UltimoLogin
    FROM    sec.Usuario
    WHERE   NombreUsuario = @NombreUsuario
      AND   Activo = 1;
END
GO

/* -----------------------------------------------------------------------------
   sp_Usuario_ActualizarUltimoLogin
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('sec.sp_Usuario_ActualizarUltimoLogin', 'P') IS NOT NULL DROP PROCEDURE sec.sp_Usuario_ActualizarUltimoLogin;
GO
CREATE PROCEDURE sec.sp_Usuario_ActualizarUltimoLogin
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sec.Usuario SET UltimoLogin = SYSUTCDATETIME() WHERE IdUsuario = @IdUsuario;
END
GO

/* -----------------------------------------------------------------------------
   sp_Usuario_Guardar : Insert o Update via MERGE
   ----------------------------------------------------------------------------- */
IF OBJECT_ID('sec.sp_Usuario_Guardar', 'P') IS NOT NULL DROP PROCEDURE sec.sp_Usuario_Guardar;
GO
CREATE PROCEDURE sec.sp_Usuario_Guardar
    @IdUsuario      INT           = NULL,
    @NombreUsuario  NVARCHAR(80),
    @NombreCompleto NVARCHAR(150),
    @Email          NVARCHAR(150),
    @PasswordHash   NVARCHAR(500),
    @Rol            NVARCHAR(30)  = 'User',
    @Activo         BIT           = 1,
    @IdSalida       INT           OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Salida TABLE (IdUsuario INT, Accion NVARCHAR(10));

    BEGIN TRY
        BEGIN TRANSACTION;

        ;WITH Origen AS (
            SELECT  IdUsuario       = ISNULL(@IdUsuario, 0),
                    NombreUsuario   = @NombreUsuario,
                    NombreCompleto  = @NombreCompleto,
                    Email           = @Email,
                    PasswordHash    = @PasswordHash,
                    Rol             = @Rol,
                    Activo          = @Activo
        )
        MERGE sec.Usuario AS Destino
        USING Origen ON Destino.IdUsuario = Origen.IdUsuario
        WHEN MATCHED THEN
            UPDATE SET  Destino.NombreUsuario  = Origen.NombreUsuario,
                        Destino.NombreCompleto = Origen.NombreCompleto,
                        Destino.Email          = Origen.Email,
                        Destino.PasswordHash   = Origen.PasswordHash,
                        Destino.Rol            = Origen.Rol,
                        Destino.Activo         = Origen.Activo
        WHEN NOT MATCHED BY TARGET THEN
            INSERT (NombreUsuario, NombreCompleto, Email, PasswordHash, Rol, Activo, FechaCreacion)
            VALUES (Origen.NombreUsuario, Origen.NombreCompleto, Origen.Email, Origen.PasswordHash, Origen.Rol, Origen.Activo, SYSUTCDATETIME())
        OUTPUT INSERTED.IdUsuario, $action INTO @Salida (IdUsuario, Accion);

        SELECT TOP 1 @IdSalida = IdUsuario FROM @Salida;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
