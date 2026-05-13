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

## Written Reflection: Copilot Features Impacting .NET Productivity

GitHub Copilot’s code completion and in-line suggestion features had the most significant impact on .NET productivity. The ability to scaffold controllers, DTOs, and service layers with just a few prompts greatly accelerated the initial setup of the solution. Copilot’s context awareness allowed it to follow existing naming conventions and patterns, reducing the need for manual corrections. Refactoring suggestions and quick generation of unit tests (including edge cases) helped maintain code quality and coverage with minimal effort. The integration with GitHub Actions for CI/CD workflows was seamless, enabling automated builds and deployments with best practices. Copilot’s ability to generate boilerplate code, such as repository and service interfaces, allowed developers to focus more on business logic rather than repetitive tasks. Overall, Copilot’s features streamlined the development process, improved consistency, and reduced the time required to deliver robust .NET solutions.
