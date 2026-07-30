/* =============================================================================
   Script          : 01_CreateDatabase.sql
   Descripcion     : Creacion de la base de datos ComunasChileDB
   Motor           : SQL Server 2012 o superior
   ============================================================================= */

USE master;
GO

IF DB_ID('ComunasChileDB') IS NOT NULL
BEGIN
    ALTER DATABASE ComunasChileDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ComunasChileDB;
END
GO

CREATE DATABASE ComunasChileDB
COLLATE Modern_Spanish_CI_AI;
GO

ALTER DATABASE ComunasChileDB SET RECOVERY SIMPLE;
GO

USE ComunasChileDB;
GO
