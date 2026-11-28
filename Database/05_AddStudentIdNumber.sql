/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 05 - ADD STUDENT ID NUMBER

   Use this script only when upgrading an existing database that
   was created before StudentIdNumber was added.

   Fresh databases created with 01_Tables.sql already include the
   column and index, so this script is not needed after a reset.

   After running this script, re-run 02_StoredProcedures.sql so the
   student procedures include @StudentIdNumber.
   ============================================================ */

USE [PPIUEnrollmentDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

IF COL_LENGTH('dbo.Students', 'StudentIdNumber') IS NULL
BEGIN
    ALTER TABLE dbo.Students
        ADD StudentIdNumber NVARCHAR(30) NULL;
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_Students_StudentIdNumber'
      AND object_id = OBJECT_ID('dbo.Students'))
BEGIN
    CREATE UNIQUE INDEX UX_Students_StudentIdNumber
        ON dbo.Students(StudentIdNumber)
        WHERE StudentIdNumber IS NOT NULL;
END
GO

PRINT 'StudentIdNumber column and unique filtered index are ready.';
GO
