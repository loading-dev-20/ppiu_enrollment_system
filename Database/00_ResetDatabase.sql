/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 00 - DATABASE RESET
   ------------------------------------------------------------
   WARNING: THIS SCRIPT IS DESTRUCTIVE.

   It permanently deletes the existing PPIUEnrollmentDB database
   (including all tables, procedures, and data) and recreates it
   empty. Run this only when you deliberately want a clean start.

   Execution order:
       00_ResetDatabase.sql
       01_Tables.sql
       02_StoredProcedures.sql
       03_SeedData.sql
       04_Verify.sql
   ============================================================ */

USE [master];
GO

SET NOCOUNT ON;
GO

IF DB_ID(N'PPIUEnrollmentDB') IS NOT NULL
BEGIN
    PRINT 'Dropping existing PPIUEnrollmentDB...';

    ALTER DATABASE [PPIUEnrollmentDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [PPIUEnrollmentDB];
END
GO

PRINT 'Creating PPIUEnrollmentDB...';

CREATE DATABASE [PPIUEnrollmentDB];
GO

ALTER DATABASE [PPIUEnrollmentDB] SET RECOVERY SIMPLE;
GO

ALTER DATABASE [PPIUEnrollmentDB] SET READ_COMMITTED_SNAPSHOT ON WITH ROLLBACK IMMEDIATE;
GO

ALTER DATABASE [PPIUEnrollmentDB] SET AUTO_CLOSE OFF;
GO

USE [PPIUEnrollmentDB];
GO

PRINT 'PPIUEnrollmentDB is ready.';
GO
