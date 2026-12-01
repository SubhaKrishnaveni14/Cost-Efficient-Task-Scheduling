# Corrected / reconstructed code

These files are reconstructed clean C# examples based on module names and snippets in the supplied PDF. They are **not the exact original source** and have not been tested against the original project/database.

## Important before use
- The PDF OCR is incomplete and several database tables/fields and ASP.NET control IDs are assumptions/placeholders.
- `.aspx.cs` files normally require matching `.aspx` markup files with the controls referenced in the code.
- Confirm table/column names, task ownership checks, database connection settings, framework version, and ACO logic against the original project.
- Password recovery, credentials, and uploads were deliberately made safer than the unsafe-looking patterns in the PDF.
- Do not commit connection strings, SMS API keys, personal data, or user-uploaded files.

## Setup outline
1. Open the original project in Visual Studio (ASP.NET Web Forms).
2. Confirm .NET Framework and SQL Server versions.
3. Create a `TaskSchedulingDb` connection-string entry in `Web.config` using local/private configuration.
4. Confirm the real schema before running any SQL.
5. Create matching Web Forms `.aspx` markup/control IDs for each code-behind.
6. Rebuild the original ACO algorithm from the original source (not present completely in the PDF).
7. Test login, authorization, allocation, task ownership, uploads/downloads, and reports.

## Included modules
- `Connection_Class.cs`: parameterized database helper
- `Helper_ACO_Hash.cs`: password hashing and verification utility (not the ACO optimizer)
- Admin and employee login examples
- Employee registration/admin grid outline
- Task allocation/list and worker queue outlines
- Report/download, task submission, ACO view, search, and safe password-recovery outline

These code files are learning/reconstruction drafts, not a ready-to-deploy application.
