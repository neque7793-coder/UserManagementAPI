# UserManagementAPI
Educational ASP.NET Core 8 Minimal API for user management. Uses an in-memory concurrent dictionary, dependency injection, JSON, input validation, request timing/logging and global exception handling. Data resets on restart. No authentication: intended for local learning, not public deployment.

## Run
Install .NET 8 SDK, then run `dotnet run --urls http://localhost:5000` in this folder. Use `requests.http` with VS Code REST Client or equivalent HTTP tooling. Run the requests in order on a fresh server. Expected status codes are indicated; tests must be executed locally.

## Copilot debugging
To complete the course requirement, review Program.cs with Microsoft Copilot, run the test requests, apply any verified corrections and record the actual prompts, findings and results in COPILOT.md. Do not enter real personal information.
