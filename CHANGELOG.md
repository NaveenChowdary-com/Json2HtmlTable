# Changelog

All notable changes to `Json2HtmlTable` and `Json2HtmlTable_Core` are documented in this file.

## [1.1.0] - 2026-12-30

### Both Packages (`Json2HtmlTable` & `Json2HtmlTable_Core`)
- Made `Json2Html` stateless and thread-safe (local `StringBuilder` per `GetJson2Html` call).
- Added HTML encoding (`System.Net.WebUtility.HtmlEncode`) for all property names and string values to prevent broken markup and XSS.
- Preserved exact numeric precision, culture-invariant formatting, and lowercase `true`/`false` booleans.
- Added tabular `<thead>`/`<tbody>` rendering for arrays of objects, including sparse objects with missing keys.
- Emitted `<th>` elements for object keys and array-of-object column headers.
- Wrapped root primitives in `<table><tr><td>...</td></tr></table>`, rendered empty root `{}`/`[]` as `<table></table>`, and nested empty containers as `<td></td>`.
- Returned `"Invalid Json"` for null, whitespace, or malformed JSON without appending `<style>`.
- Updated default styling CSS to include `td,th{padding: 1px;}`.
- Added XML documentation comments on `Json2Html` and `GetJson2Html`.
- Enabled SourceLink, deterministic Release builds, symbol packages (`.snupkg`), package validation, and NuGet audit.
- Replaced GPLv2 `LICENSE` file with MIT to match package metadata.
- Added xUnit test suites (`Json2HtmlTable_Core.Tests` and `Json2HtmlTable.Tests`).

### `Json2HtmlTable_Core` (Standalone Source)
- Multi-targeted `netstandard2.0;net10.0` (replacing `net11.0`-only target) with `<IsPackable>false</IsPackable>`.
- Referenced `System.Text.Json` `8.0.5` conditionally for `netstandard2.0` only; zero external dependencies on `net10.0`.

### `Json2HtmlTable` (.NET Framework)
- Modernized `Json2HtmlTable.csproj` to SDK-style multi-targeting `net462;net481` with `Newtonsoft.Json` `13.0.4`.
- Removed obsolete `packages.config`, `Properties/AssemblyInfo.cs`, and `Json2HtmlTable.nuspec` (fixed previous `Newtonsoft.Json` version mismatch and `<owners>` typo).
- Preserved ISO date strings verbatim using `DateParseHandling.None` and exact decimal values using `FloatParseHandling.Decimal`.
