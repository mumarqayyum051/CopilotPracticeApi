# Copilot Evidence Checklist

Use this checklist to collect the required screenshots and links after this project is pushed to a Cinnova GitHub repository.

## 1. .NET PR With Copilot Review Comments Visible

Create a pull request that changes a C# file, such as:

- `src/CopilotPracticeApi.Api/Controllers/CustomersController.cs`
- `src/CopilotPracticeApi.Api/Controllers/OrdersController.cs`
- `tests/CopilotPracticeApi.Tests/Controllers/CustomersControllerTests.cs`

Open the PR conversation or files-changed tab and capture a screenshot where GitHub Copilot review comments are visible.

Evidence to collect:

- Screenshot showing the PR title
- Screenshot showing at least one Copilot code review comment with C#-specific feedback

## 2. Applied Copilot Suggestion In A C# File

In VS Code or Visual Studio, open a C# file and ask Copilot to make a small improvement.

Recommended target:

- `src/CopilotPracticeApi.Api/Controllers/ItemsController.cs`

Suggested prompt:

```text
Add simple validation to the Create action so price cannot be negative and stock quantity cannot be below zero.
```

Apply the suggestion and capture a screenshot showing the accepted C# code change.

Evidence to collect:

- Screenshot showing the applied suggestion in a `.cs` file
- Include enough editor context to show this is a C# file in the repository

## 3. Link To `.github/copilot-instructions.md`

After pushing this project to a Cinnova repository, use the GitHub URL for:

```text
.github/copilot-instructions.md
```

Local file created:

```text
D:\CopilotPracticeApi\.github\copilot-instructions.md
```

Evidence to collect:

- GitHub link to `.github/copilot-instructions.md` in the Cinnova repository

## 4. Automatic Copilot Code Review Active

Open the Cinnova repository settings in GitHub and navigate to the Copilot code review configuration.

Evidence to collect:

- Screenshot showing automatic Copilot code review is enabled for the repository
- Include the repository name in the screenshot if possible

## Suggested Verification Commands

Run these before creating your PR:

```powershell
dotnet build D:\CopilotPracticeApi\CopilotPracticeApi.slnx
dotnet test D:\CopilotPracticeApi\CopilotPracticeApi.slnx
```
