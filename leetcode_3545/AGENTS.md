# Repository Guidelines

## Project Structure

This directory contains LeetCode 3545, *Minimum Deletions for At Most K Distinct Characters*, in the larger `Leetcode_folder` repository. Keep changes scoped to this problem.

- `leetcode_3545/Program.cs` contains the problem statement and console entry point. Add solution methods to `Program`.
- `leetcode_3545/leetcode_3545.csproj` targets .NET 11 with nullable reference types and implicit usings enabled.
- `.vscode/` contains build and debug configurations. Leave generated `bin/` and `obj/` directories out of commits.

## Build and Run

Use the .NET 11 SDK. Run these commands from the directory containing this guide.

- `dotnet build ./leetcode_3545` restores dependencies and builds the Debug executable.
- `dotnet run --project ./leetcode_3545` builds and runs the console app. Add `--no-build` to reuse the last build.

## Coding Style and Documentation

Follow the local `.editorconfig`. Use four spaces for C# and two for project XML and JSON. Keep the file-scoped `leetcode_3545` namespace. Use PascalCase for methods such as `MinDeletion` and camelCase for parameters and locals such as `distinctCount`.

Keep the XML summary directly above `Main`. When updating the statement, follow `../LEETCODE_MAIN_XML_BILINGUAL_DOCUMENTATION_SPEC.md`. Include the English statement followed by Traditional Chinese, with official links, examples, and constraints in both languages.

## Testing

The current entry point prints `Hello, World!`. There is no test project or coverage threshold. When implementing a solution, add named cases in `Main` that compare actual and expected results. Run them with `dotnet run --project ./leetcode_3545`.

| Case | Input | Expected deletions |
| --- | --- | --- |
| AlreadyWithinLimit | `"aabb", k = 2` | 0 |
| EqualFrequencies | `"abc", k = 2` | 1 |
| KeepMostFrequent | `"aaabbc", k = 1` | 3 |

## Commits and Pull Requests

Recent commits use short, action-oriented subjects in English or Traditional Chinese. For example, `Add solution for LeetCode 3545`. In the pull request, describe the approach, time and space complexity, and verification results. Link any related issue.
