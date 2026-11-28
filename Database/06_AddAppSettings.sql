/* ============================================================
   PPIU ENROLLMENT SYSTEM
   FILE 06 - ADD APPLICATION SETTINGS

   Use this script when upgrading an existing database.
   Fresh databases created with 01_Tables.sql already include
   the AppSettings table and default rows.

   After running this script, re-run 02_StoredProcedures.sql.
   ============================================================ */

USE [PPIUEnrollmentDB];
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.AppSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AppSettings
    (
        SettingKey   NVARCHAR(50) NOT NULL
            CONSTRAINT PK_AppSettings PRIMARY KEY,
        SettingValue NVARCHAR(255) NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'InstitutionName')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'InstitutionName', N'Phnom Penh International University');

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'InstitutionAddress')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'InstitutionAddress', N'Phnom Penh, Cambodia');

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'ContactEmail')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'ContactEmail', N'info@ppiu.edu');

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'ContactPhone')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'ContactPhone', N'');

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'DefaultPageSize')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'DefaultPageSize', N'20');

IF NOT EXISTS (SELECT 1 FROM dbo.AppSettings WHERE SettingKey = N'Theme')
    INSERT dbo.AppSettings (SettingKey, SettingValue)
    VALUES (N'Theme', N'Light');
GO

PRINT 'AppSettings table and defaults are ready.';
GO
