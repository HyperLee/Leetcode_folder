# Repository Guidelines

## Project Structure

This directory is the LeetCode 2295 project in a shared LeetCode repository. `leetcode_2295/leetcode_2295.csproj` defines a .NET 11 console application. `leetcode_2295/Program.cs` contains `Main` and the problem statement in English and Traditional Chinese. Keep both versions of the statement in sync when editing it. `.vscode/` contains the build task and debugger launch configuration. The project currently has no separate assets directory.

## Build, Run, and Debug

Use the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_2295/leetcode_2295.csproj` restores dependencies and builds the console application.
- `dotnet run --project leetcode_2295/leetcode_2295.csproj` runs the application. The starter currently prints `Hello, World!`.
- `dotnet format leetcode_2295/leetcode_2295.csproj --verify-no-changes` checks formatting without editing files.
- In VS Code, open this directory and press F5 with **Debug leetcode_2295** selected to build and launch under the debugger.

## Coding Style and Naming

Follow `.editorconfig`. Use four spaces for C# and two spaces for JSON and project XML. Place C# opening braces on their own lines and prefer explicit local types. Use PascalCase for types and methods and camelCase for parameters and local variables. Preserve the existing file-scoped `leetcode_2295` namespace.

## Testing Guidelines

The starter has no test project, test framework, or coverage threshold. A console run checks startup. When implementing or changing the solution, exercise the problem examples and add a case where one operation replaces a value introduced by an earlier operation. Check the full output array, including the order of untouched elements.

## Commits and Pull Requests

Follow the parent repository’s short, action-oriented commit subjects, such as `Implement LeetCode 2301 solutions`. Keep changes scoped to problem 2295. In the pull request, summarize the change, list the validation performed, and link any related issue. For algorithm changes, include the time and space complexity.
