# Repository Guidelines

## Project Structure

This directory contains the C# console project for LeetCode 1357, “Apply Discount Every n Orders,” within the larger LeetCode repository. `leetcode_1357/Program.cs` contains the console entry point and the English and Traditional Chinese problem descriptions. `leetcode_1357/leetcode_1357.csproj` targets `net11.0` and enables nullable reference types and implicit usings. `.vscode/` contains the build task and debugger configuration. There are currently no separate test or asset directories.

## Build, Run, and Debug

Use the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_1357/leetcode_1357.csproj` restores dependencies and compiles the project.
- `dotnet run --project leetcode_1357/leetcode_1357.csproj` runs the console app. The scaffold currently prints `Hello, World!`.
- Open this directory in VS Code and press F5 with `Debug leetcode_1357` selected. The configuration builds the Debug target before launching it.

## Coding Style and Naming

Follow `.editorconfig`. Use four spaces for C#, two spaces for project XML and JSON, and place C# opening braces on their own lines. Prefer explicit types and file-scoped namespaces. Use PascalCase for types and methods, camelCase for parameters and locals, and `_camelCase` for private instance fields. Preserve the constructor and method signatures expected by the LeetCode C# submission template.

## Testing Guidelines

The project has no automated test framework or coverage threshold. Build and run it as a smoke check. When implementing or changing `Cashier`, compare the sample bill sequence with the expected totals and check the first and subsequent discount boundaries, `n = 1`, and fractional totals within `1e-5`. Keep case names descriptive, such as `AppliesDiscountOnEveryNthOrder`.

## Commits and Pull Requests

Follow the parent repository’s short, imperative commit subjects, such as `Add solutions for LeetCode 3946`. Keep changes scoped to problem 1357. In a pull request, summarize the change, link any related issue, and report the commands and cases you verified. For algorithm changes, include the time and space complexity.
