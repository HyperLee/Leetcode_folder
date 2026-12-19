# Repository Guidelines

## Project Structure

This directory contains a .NET 11 console project for LeetCode 1961, *Check If String Is a Prefix of Array*. Keep the solution and console examples in `leetcode_1961/Program.cs`. Preserve the English and Traditional Chinese problem description above `Main`.

The project file `leetcode_1961/leetcode_1961.csproj` enables nullable reference types and implicit usings. VS Code build and debug settings live in `.vscode/`. Keep generated `bin/` and `obj/` files out of commits.

## Build and Run

Use the .NET 11 SDK and run these commands from the directory containing this guide.

- `dotnet build leetcode_1961` restores dependencies and builds the Debug executable.
- `dotnet run --project leetcode_1961 --no-build` runs the last build. Rebuild after editing the source.
- `dotnet format whitespace leetcode_1961/leetcode_1961.csproj --verify-no-changes --no-restore` checks whitespace after a build without editing files.

## Coding Style and Naming

Follow `.editorconfig`. Use four spaces for C# and two for project XML. Keep the file-scoped `leetcode_1961` namespace and place opening braces on separate lines. Use PascalCase for types and methods such as `IsPrefixString`, and camelCase for parameters and locals such as `words` and `wordIndex`.

## Testing Guidelines

The scaffold prints `Hello, World!` and has no test framework or coverage threshold. When adding a solution, call it from `Main` with named cases and compare actual results with expected values. Run the build and run commands above.

For `words = ["ab", "cd", "ef"]`, include these cases:

- `MatchesWholeWords` expects `true` for `"abcd"`.
- `EndsInsideWord` expects `false` for `"abc"`.
- `SkipsFirstWord` expects `false` for `"cd"`.

## Commits and Pull Requests

Follow recent history with short, imperative subjects such as `Add LeetCode 1961 prefix checks`. Keep changes focused on this problem. In the pull request, summarize the approach, explain time and space complexity for algorithm changes, report validation results, and link any related issue.
