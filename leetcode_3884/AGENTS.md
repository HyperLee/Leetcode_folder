# Repository Guidelines

## Project Structure

This directory contains the C# console project for LeetCode 3884, First Matching Character From Both Ends. The entry point and bilingual problem notes are in `leetcode_3884/Program.cs`. The project file, `leetcode_3884/leetcode_3884.csproj`, targets `net11.0` and enables nullable reference types and implicit usings. The `.vscode/` folder contains build and debug configurations. There are no separate test or asset directories.

## Build and Run

Use the .NET 11 SDK. Run these commands from the directory containing this guide.

- `dotnet build leetcode_3884/leetcode_3884.csproj` restores dependencies and compiles the project.
- `dotnet run --project leetcode_3884/leetcode_3884.csproj` builds and runs the console app. The current scaffold prints `Hello, World!`.
- In VS Code, select **Debug leetcode_3884** to build and launch the app with the debugger.

## Coding Style

Follow `.editorconfig`. Use four spaces for C# and two for project XML and JSON. Prefer explicit local types, file-scoped namespaces, and braces on their own lines. Use PascalCase for types and methods, and camelCase for local variables and parameters. Preserve the existing `leetcode_3884` namespace and the English and Traditional Chinese problem notes when editing `Program.cs`.

## Testing

The scaffold has no automated test framework or coverage target. When adding the solution, verify the problem examples and check a match at index zero, a later match, and an even-length input with no match. Give any new checks descriptive names and report the command and results in the pull request.

## Commits and Pull Requests

Follow the parent repository's recent history with a short, action-oriented subject, such as `Add LeetCode 1202 project scaffold`. Both English and Traditional Chinese subjects appear in the history. Keep changes focused on this problem. In the pull request, summarize the change, report local verification, and link an issue when one exists. For solution changes, state the time and space complexity.
