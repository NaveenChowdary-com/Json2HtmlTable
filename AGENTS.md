# AGENTS.md

Repository guidance for AI coding agents and contributors working in `Json2HtmlTable`.

## Repository Layout

- `Json2Html.cs` / `Json2HtmlTable.csproj` — .NET Framework SDK-style library (`net462;net481`) using `Newtonsoft.Json` `13.0.4`. Uses `EnableDefaultCompileItems=false` so nested projects are not compiled into the root project.
- `Json2HtmlTable_Core/` — standalone non-packable SDK-style library (`netstandard2.0;net10.0`, `<IsPackable>false</IsPackable>`) using `System.Text.Json` (conditional `8.0.5` package on `netstandard2.0` only; zero external dependencies on `net10.0`).
- `Json2HtmlTable.Tests/` — xUnit test project targeting `net481`.
- `Json2HtmlTable_Core.Tests/` — xUnit test project targeting `net10.0;net11.0`.
- `icon.png`, `README.md`, `LICENSE`, `CHANGELOG.md` — shared package assets and documentation.

## Common Commands

```bash
# Build solution
dotnet build Json2HtmlTable.sln -c Release

# Run all tests (Core + Framework)
dotnet test Json2HtmlTable.sln -c Release

# Pack NuGet package (.nupkg + .snupkg) — Framework package only
dotnet pack Json2HtmlTable.csproj -c Release
```

## Coding Conventions

- Keep `Json2Html` in both packages behaviorally aligned, stateless, and thread-safe.
- Always encode JSON property names and string values with `System.Net.WebUtility.HtmlEncode`.
- Preserve exact numeric precision, culture-invariant formatting, and lowercase `true`/`false`.
- Return `"Invalid Json"` without appending `<style>` for null, whitespace, or invalid JSON.
- Avoid LINQ `.Any()` double enumeration and string concatenation inside `StringBuilder.Append`.
- Maintain XML doc comments on public types and members (`GenerateDocumentationFile=true`).
