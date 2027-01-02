# SchoolMS.MCP

Separate ASP.NET Core MCP server for the existing EMS database.

This build hosts Streamable HTTP at `/mcp`, requires API-key authentication, and exposes school tools. List tools are read-only. `CreateCampus` inserts a campus.

## Configure API keys

Do not put plaintext API keys in source control.

1. Generate a long random key.
2. Hash it with SHA-256 and store only the hex hash.
3. Bind the hash to a server-side role and tenant scope.

PowerShell hash example:

```powershell
$key = "replace-with-a-long-random-secret"
$sha = [Security.Cryptography.SHA256]::Create()
-join ($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($key)) | ForEach-Object { $_.ToString("X2") })
```

User secrets example:

```powershell
dotnet user-secrets set "McpAuth:ApiKeys:0:Name" "campus-main" --project SchoolMS.MCP
dotnet user-secrets set "McpAuth:ApiKeys:0:KeyHash" "PASTE_SHA256_HEX" --project SchoolMS.MCP
dotnet user-secrets set "McpAuth:ApiKeys:0:Role" "campus_admin" --project SchoolMS.MCP
dotnet user-secrets set "McpAuth:ApiKeys:0:InstituteId" "3" --project SchoolMS.MCP
dotnet user-secrets set "McpAuth:ApiKeys:0:CampusId" "4" --project SchoolMS.MCP
```

`super_admin` keys must omit `CampusId`. Campus-scoped roles must set both `InstituteId` and `CampusId`. Tenant values from MCP tool arguments are never used as authorization.

## Configure the database

`appsettings.json` contains only a placeholder `ConnectionStrings:SchoolMSConnection`.

In Development, if that placeholder is unchanged, MCP loads the same `dbconnection.txt` file used by SchoolMS and connects to the EMS database.

You can also supply an explicit connection through user secrets or the environment:

```powershell
dotnet user-secrets set "ConnectionStrings:SchoolMSConnection" "Server=YOUR_SQL_SERVER;Database=EMS;User Id=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True" --project SchoolMS.MCP
```

MCP queries are parameterized. Read tools use a read-only connection intent. `CreateCampus` uses a writable connection.

## Tools

- `GetSchools`
- `GetBranches`
- `CreateCampus`
- `GetStudents`
- `GetStudentById`
- `GetClasses`
- `GetSections`
- `GetSubjects`
- `GetEmployees`
- `GetStudentFees`
- `GetUnpaidFees`

Filters use EMS names: `CampusId`, `ClassId`, and `Section` text. There is no `BranchId` or `SectionId`. List tools are paginated. Sensitive student and staff fields are omitted.

## Run

```powershell
dotnet run --project SchoolMS.MCP --launch-profile https
```

- Health: `https://localhost:7088/health`
- MCP: `https://localhost:7088/mcp`
- Send `Authorization: Bearer <api-key>` or `X-Api-Key: <api-key>`

Development may allow HTTP on loopback for local MCP Inspector testing. Production requires HTTPS and a configured API key.
