# Migration Commands - ORACLE

## Initial revision

> dotnet ef migrations add InitialOracleConfigSettingsDbMigration -c ConfigSettingsDbContext -o Data/Migrations/ConfigSettingDb
> dotnet ef migrations add InitialOracleExportBufferDbMigration -c ExportBufferDbContext -o Data/Migrations/ExportBufferDb
> dotnet ef migrations add InitialOracleImportBufferDbMigration -c ImportBufferDbContext -o Data/Migrations/ImportBufferDb

##   !!!!!!!!!!!!   ====>   In the designer file you must update the DbContext e.g. CustomExportBufferDbContext => ExportBufferDbContext