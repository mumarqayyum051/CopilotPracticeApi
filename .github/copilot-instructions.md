# Copilot Instructions

This repository contains an ASP.NET Core Web API used for C# and .NET testing practice.

## Project Context

- API project: `src/CopilotPracticeApi.Api`
- Test project: `tests/CopilotPracticeApi.Tests`
- Main API pattern: controllers plus DTO records
- Current resources: Customers, Orders, Invoices, and Items
- Tests currently use xUnit, with room to add MSTest, NUnit, Moq, EF Core SQLite, and FluentAssertions practice projects.

## C# Guidelines

- Use nullable reference types correctly.
- Prefer small DTO records for request and response models.
- Keep controller actions simple and readable.
- Return appropriate ASP.NET Core action results:
  - `Ok(...)` for successful reads
  - `CreatedAtAction(...)` for creates
  - `NoContent()` for successful updates and deletes
  - `NotFound()` when an entity cannot be found
- Avoid adding database or authentication dependencies unless the task explicitly asks for them.

## Test Guidelines

- Add tests for new behavior before implementation when practical.
- Keep test names descriptive.
- For MSTest practice, use the convention `MethodName_StateUnderTest_ExpectedBehaviour`.
- For repository tests, prefer SQLite in-memory over EF Core InMemory when relational behavior matters.
- Cover edge cases for utility code, including null, empty, whitespace, invalid values, and boundary values.
- Use FluentAssertions when converting existing assertion-heavy test classes.

## Pull Request Review Expectations

When reviewing C# changes, focus on:

- Controller route correctness
- DTO shape and naming consistency
- Nullability issues
- Missing validation or edge cases
- Test coverage gaps
- Async usage when I/O or EF Core is introduced
- Whether generated test stubs compile
