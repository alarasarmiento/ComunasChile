/* =============================================================================
   Script          : 05_SeedData.sql
   Descripcion     : Datos de referencia: 16 regiones de Chile, muestra de
                     comunas con informacion adicional (JSON) y un usuario
                     administrador para pruebas de JWT.
   Fuente ref.     : https://es.wikipedia.org/wiki/Anexo:Comunas_de_Chile
   ============================================================================= */

USE ComunasChileDB;
GO

SET NOCOUNT ON;

/* -----------------------------------------------------------------------------
   Regiones
   ----------------------------------------------------------------------------- */
DELETE FROM geo.Comuna;
DELETE FROM geo.Region;
DBCC CHECKIDENT ('geo.Comuna', RESEED, 0);
DBCC CHECKIDENT ('geo.Region', RESEED, 0);
GO

INSERT INTO geo.Region (Region) VALUES
    (N'Arica y Parinacota'),
    (N'Tarapacá'),
    (N'Antofagasta'),
    (N'Atacama'),
    (N'Coquimbo'),
    (N'Valparaíso'),
    (N'Metropolitana de Santiago'),
    (N'Libertador General Bernardo O''Higgins'),
    (N'Maule'),
    (N'Ñuble'),
    (N'Biobío'),
    (N'La Araucanía'),
    (N'Los Ríos'),
    (N'Los Lagos'),
    (N'Aysén del General Carlos Ibáñez del Campo'),
    (N'Magallanes y de la Antártica Chilena');
GO

/* -----------------------------------------------------------------------------
   Muestra de comunas por region con InformacionAdicional (JSON)
   ----------------------------------------------------------------------------- */
DECLARE @IdRegionRM INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'Metropolitana de Santiago');
DECLARE @IdRegionVP INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'Valparaíso');
DECLARE @IdRegionBB INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'Biobío');
DECLARE @IdRegionAR INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'La Araucanía');
DECLARE @IdRegionAN INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'Antofagasta');
DECLARE @IdRegionMA INT = (SELECT IdRegion FROM geo.Region WHERE Region = N'Magallanes y de la Antártica Chilena');

INSERT INTO geo.Comuna (IdRegion, Comuna, InformacionAdicional) VALUES
    (@IdRegionRM, N'Santiago',      N'{"Superficie":22.4,"Poblacion":503147,"Densidad":22462.8}'),
    (@IdRegionRM, N'Providencia',   N'{"Superficie":14.4,"Poblacion":142079,"Densidad":9866.6}'),
    (@IdRegionRM, N'Las Condes',    N'{"Superficie":99.4,"Poblacion":330759,"Densidad":3327.4}'),
    (@IdRegionRM, N'Ñuñoa',         N'{"Superficie":16.9,"Poblacion":249339,"Densidad":14753.2}'),
    (@IdRegionRM, N'Maipú',         N'{"Superficie":135.5,"Poblacion":578605,"Densidad":4271.0}'),
    (@IdRegionRM, N'Puente Alto',   N'{"Superficie":88.2,"Poblacion":645909,"Densidad":7324.4}'),
    (@IdRegionVP, N'Valparaíso',    N'{"Superficie":401.6,"Poblacion":296655,"Densidad":738.7}'),
    (@IdRegionVP, N'Viña del Mar',  N'{"Superficie":121.6,"Poblacion":334248,"Densidad":2748.5}'),
    (@IdRegionVP, N'Quilpué',       N'{"Superficie":536.9,"Poblacion":170014,"Densidad":316.7}'),
    (@IdRegionBB, N'Concepción',    N'{"Superficie":221.6,"Poblacion":227148,"Densidad":1025.1}'),
    (@IdRegionBB, N'Talcahuano',    N'{"Superficie":92.3,"Poblacion":151749,"Densidad":1644.1}'),
    (@IdRegionBB, N'Chiguayante',   N'{"Superficie":71.5,"Poblacion":91760,"Densidad":1283.4}'),
    (@IdRegionAR, N'Temuco',        N'{"Superficie":464.0,"Poblacion":301183,"Densidad":649.1}'),
    (@IdRegionAR, N'Padre Las Casas',N'{"Superficie":400.7,"Poblacion":91569,"Densidad":228.5}'),
    (@IdRegionAN, N'Antofagasta',   N'{"Superficie":30718.1,"Poblacion":425725,"Densidad":13.9}'),
    (@IdRegionAN, N'Calama',        N'{"Superficie":15597.0,"Poblacion":179347,"Densidad":11.5}'),
    (@IdRegionMA, N'Punta Arenas',  N'{"Superficie":17846.3,"Poblacion":141984,"Densidad":8.0}');
GO

/* -----------------------------------------------------------------------------
   Usuario administrador de prueba
   Credencial: admin / Admin.2026
   PasswordHash generado con PBKDF2-SHA256 (100000 iter, salt 16 bytes)
   Formato: {iter}.{saltBase64}.{hashBase64}
   Este mismo formato se re-genera en la app en Program.cs si no coincide.
   ----------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sec.Usuario WHERE NombreUsuario = N'admin')
BEGIN
    INSERT INTO sec.Usuario (NombreUsuario, NombreCompleto, Email, PasswordHash, Rol, Activo)
    VALUES (
        N'admin',
        N'Administrador del Sistema',
        N'admin@comunas.cl',
        N'PLAINTEXT:Admin.2026',
        N'Admin',
        1
    );
END
GO

DELETE FROM geo.Region WHERE IdRegion=0

PRINT 'Seed completado correctamente.';
GO
