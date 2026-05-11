# Copilot Practice API

Small ASP.NET Core Web API project for practicing GitHub Copilot with controller and DTO patterns.

## Projects

- `src/CopilotPracticeApi.Api` - Web API project
- `tests/CopilotPracticeApi.Tests` - xUnit tests for controller behavior

## API Areas

- Customers
- Orders
- Invoices
- Items

Each area has DTOs for reading, creating, and updating records. Controllers use in-memory lists so you can focus on Copilot suggestions without setting up a database.

## Commands

```powershell
dotnet build D:\CopilotPracticeApi\CopilotPracticeApi.slnx
dotnet test D:\CopilotPracticeApi\CopilotPracticeApi.slnx
dotnet run --project D:\CopilotPracticeApi\src\CopilotPracticeApi.Api\CopilotPracticeApi.Api.csproj
```

When the app is running in development mode, the OpenAPI document is available at `/openapi/v1.json`.
