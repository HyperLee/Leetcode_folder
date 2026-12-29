# Repository Guidelines

## Project Structure

This directory contains the .NET 11 console project for LeetCode 3530, Maximum Profit from Valid Topological Order in DAG.

- `Problem.md` explains the constraints and worked examples in Traditional Chinese.
- `leetcode_3530/Program.cs` contains the bilingual problem summary and the `Main` entry point. Keep the solver in a separate method so local checks can call it directly.
- `leetcode_3530/leetcode_3530.csproj` enables nullable reference types and implicit usings.
- `.vscode/` contains build and debug settings. Keep generated `bin/` and `obj/` files out of commits.

## Build and Run

Use the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_3530/leetcode_3530.csproj` restores dependencies and builds the Debug executable.
- `dotnet run --project leetcode_3530 --no-build` runs the last build. Omit `--no-build` after editing source files.

For debugging, open this directory in VS Code and press F5. The launch configuration builds the project first.

## Coding Style and Naming

Follow `.editorconfig`. Use four spaces for C# and two for JSON and project files. Keep the file-scoped `leetcode_3530` namespace and place opening braces on new lines. Use PascalCase for types and methods (`MaxProfit`) and camelCase for parameters and locals (`nodeIndex`). Distinguish zero-based node IDs from one-based processing positions.

## Testing Guidelines

The project has no test framework or coverage threshold. Currently, `Main` only prints `Hello, World!`. When adding a solver, run both examples from `Problem.md` and check for profits of `8` and `25`, respectively. Add cases for a single node, independent nodes, and a forced chain. Name checks by scenario and expected result, such as `SingleNode_ReturnsScore`.

## Commits and Pull Requests

The parent repository uses short, action-oriented subjects in English or Traditional Chinese, such as `Add solutions for LeetCode 3964`. Keep changes scoped to problem 3530. In pull requests, describe the algorithm, time and space complexity, and verification results. Link any related issue.
