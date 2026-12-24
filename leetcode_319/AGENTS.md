# Repository Guidelines

## Project Structure

This directory contains the LeetCode 319 (Bulb Switcher) console project within the larger `Leetcode_folder` repository. Keep changes scoped to this exercise.

- `leetcode_319/Program.cs` contains the bilingual problem statement and the `Main` entry point. Put solution methods in `Program` and keep console examples in `Main`.
- `leetcode_319/leetcode_319.csproj` targets `net11.0` with nullable reference types and implicit usings enabled.
- `.vscode/` contains launch and task settings. Leave generated `bin/` and `obj/` files out of commits.

## Build and Run

Install the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_319/leetcode_319.csproj` restores dependencies and compiles the project.
- `dotnet run --project leetcode_319` builds and runs the console app. The starter program prints `Hello, World!`.
- `dotnet format leetcode_319/leetcode_319.csproj whitespace --verify-no-changes --no-restore` checks formatting after a build without editing files.

## Coding Style and Naming

Follow `.editorconfig`. Use four spaces for C#, two for JSON and project files, and opening braces on separate lines. Keep the file-scoped `leetcode_319` namespace. Use PascalCase for methods such as `BulbSwitch` and camelCase for parameters and locals. Preserve the English and Traditional Chinese XML documentation.

## Testing

This exercise has no automated test project or coverage threshold. When implementing the solution, call it from `Main` and compare the console results with these expected values.

| Input | Expected bulbs on |
| --- | --- |
| 0 | 0 |
| 1 | 1 |
| 8 | 2 |
| 9 | 3 |
| 10 | 3 |

The last three cases check that the count increases exactly at a perfect square. Run the same cases against each alternative implementation.

## Commits and Pull Requests

Follow the parent repository’s short, action-oriented commit subjects in English or Traditional Chinese, such as `Add LeetCode 319 solution`. In pull requests, link the problem or related issue, summarize the algorithm and its time and space complexity, and report the build result and cases checked.
