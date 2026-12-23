# Repository Guidelines

## Project Structure

This directory contains the .NET 11 console project for LeetCode 2262, *Total Appeal of A String*. The parent Git repository groups problems in separate directories. Keep changes for this problem inside `leetcode_2262/`.

- `leetcode_2262/Program.cs` contains the bilingual problem statement, `Main`, and two solutions. `AppealSum` counts each character’s contribution. `AppealSum2` tracks the appeal of substrings ending at each position.
- `leetcode_2262/leetcode_2262.csproj` enables nullable reference types and implicit usings.
- `.vscode/` contains build and debug settings. Keep generated `bin/` and `obj/` files out of commits.

## Build and Run

Use the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_2262/leetcode_2262.csproj` restores dependencies and builds the Debug executable.
- `dotnet run --project leetcode_2262 --no-build` runs the last Debug build. Rebuild after editing.
- `dotnet format whitespace leetcode_2262/leetcode_2262.csproj --verify-no-changes` checks formatting without modifying files.

## Coding Style

Follow `.editorconfig`. Use four spaces for C# indentation, place opening braces on separate lines, and prefer explicit local types. Use PascalCase for methods and camelCase for parameters and locals. Preserve the file-scoped namespace and bilingual XML documentation.

Keep totals as `long`. In `AppealSum`, cast before multiplying so large contributions cannot overflow an `int`.

## Testing

There is no test project or coverage threshold. `Main` currently prints `Hello, World!` without exercising either solution. When changing an algorithm, add named checks in `Main` and run the build and run commands above. Call both methods on a `new Program()` instance and compare each result with the expected value.

| Case | Input | Expected |
| --- | --- | --- |
| Single character | `"a"` | 1 |
| Repeated character | `"aaaa"` | 10 |
| Mixed repeats | `"abbca"` | 28 |

## Commits and Pull Requests

Recent repository commits use short, action-oriented subjects in English or Traditional Chinese. For example, `Add regression cases for LeetCode 2262`. Keep each commit focused on one change.

In the pull request, identify the problem, explain any algorithm or complexity changes, and list the checks run and their results. Link a related issue when available.
