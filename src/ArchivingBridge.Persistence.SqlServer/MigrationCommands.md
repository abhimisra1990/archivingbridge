# Migration Commands - SQL Server

## Initial revision

> dotnet ef migrations add InitialSqlServerConfigSettingsDbMigration -c ConfigSettingsDbContext -o Data/Migrations/ConfigSettingDb
> dotnet ef migrations add InitialSqlServerExportBufferDbMigration -c ExportBufferDbContext -o Data/Migrations/ExportBufferDb
> dotnet ef migrations add InitialSqlServerImportBufferDbMigration -c ImportBufferDbContext -o Data/Migrations/ImportBufferDb