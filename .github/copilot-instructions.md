# Here, Cinnova means this project
# Cinnova .NET Team — Copilot Review Instructions 
## Code Style - All public APIs must have XML documentation comments (///). - Follow namespace convention: Cinnova.[Domain].[Feature] (e.g. 
Cinnova.Orders.Services). - Prefer async/await throughout; never use .Result or .Wait() on Task. - Use nullable reference types (#nullable enable); all parameters must be non-nullable 
or 
explicitly annotated with ?. - Use record types for DTOs and value objects where applicable.
## Testing - Unit tests use MSTest with Moq for mocking. Test class name: [ClassName]Tests. - Every public service method must have at least: happy-path, null-input, and exception 
tests. - Do not test EF Core DbContext directly; use an in-memory provider or mock 
IRepository. 
 
## Security - Never log sensitive data (passwords, tokens, PII). - Validate all inputs before passing to EF Core or Dataverse API. - Flag any use of dynamic SQL or raw string interpolation in queries. 
 
## Azure DevOps - Every PR description must include the ADO work item ID: Resolves AB#<id>. - Commit messages follow: [AB#<id>] <type>: <short description>. 
 
## Deprecated Patterns - Flag any use of HttpClient created with new HttpClient() — use IHttpClientFactory. - Flag synchronous EF Core calls (e.g. .ToList() without Async). - Flag any use of var where the type is not obvious from the right-hand side.