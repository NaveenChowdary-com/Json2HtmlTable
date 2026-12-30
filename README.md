# Json2HtmlTable

Convert simple, complex, or nested JSON strings into clean, HTML-encoded HTML `<table>` markup.

Live demo: https://naveenchowdary.com/Blog/Json2Html

## Packages & Source

| Item | Target Frameworks | JSON Library | Distribution |
| --- | --- | --- | --- |
| **`Json2HtmlTable`** | `net462`, `net481` | `Newtonsoft.Json` `13.0.4` | NuGet package |
| **`Json2HtmlTable_Core`** | `netstandard2.0`, `net10.0` | `System.Text.Json` (zero external deps on `net10.0`) | Standalone source code (`Json2HtmlTable_Core/Json2Html.cs`) |

## Installation

Only **`Json2HtmlTable`** (.NET Framework) is published as a NuGet package from this repository.

### .NET CLI

```bash
dotnet add package Json2HtmlTable --version 1.1.0
```

### Package Manager Console

```powershell
Install-Package Json2HtmlTable -Version 1.1.0
```

For modern .NET / .NET Standard, copy the standalone source file `Json2HtmlTable_Core/Json2Html.cs` directly into your project.

## Usage

### Basic Object

```csharp
using Json2HtmlTable_Core; // or using Json2HtmlTable; for .NET Framework

var converter = new Json2Html();
string json = """{"name":"Alice","age":30}""";
string html = converter.GetJson2Html(json);
```

Output:

```html
<table><tr><th>name</th><td>Alice</td></tr><tr><th>age</th><td>30</td></tr></table>
```

### Array of Objects (Tabular Output)

Arrays containing objects are rendered with `<thead>` and `<tbody>`, including sparse keys (missing properties produce empty `<td></td>` cells):

```csharp
string json = """[{"id":1,"name":"Alice"},{"id":2,"role":"Admin"}]""";
string html = converter.GetJson2Html(json);
```

Output:

```html
<table><thead><tr><th>id</th><th>name</th><th>role</th></tr></thead><tbody><tr><td>1</td><td>Alice</td><td></td></tr><tr><td>2</td><td></td><td>Admin</td></tr></tbody></table>
```

### Default Styling

Pass `setDefaultStyle: true` to append the built-in `<style>` block to valid HTML output:

```csharp
string html = new Json2Html().GetJson2Html("""{"status":"ok"}""", setDefaultStyle: true);
```

Appended CSS:

```html
<style>table,td,th{border:1px solid #000;border-collapse:collapse;padding:0;margin:0}table table{border-style:hidden;width:100%}td,th{padding: 1px;}</style>
```

## API Reference

```csharp
public class Json2Html
{
    public string GetJson2Html(string jsonTxt, bool setDefaultStyle = false);
}
```

- **Stateless & thread-safe**: Each call uses a local `StringBuilder`, so a single `Json2Html` instance can be safely reused across calls and threads.
- **XSS-safe encoding**: All property names and string values are encoded with `System.Net.WebUtility.HtmlEncode`.
- **Precision & culture invariance**: Numeric values preserve exact precision and invariant formatting; booleans render as lowercase `true`/`false`; `null` renders as `null`.
- **Lenient parsing**: Supports trailing commas and comments (`//`, `/* ... */`).
- **Empty containers**: Root `{}` and `[]` render as `<table></table>`; nested empty containers render as `<td></td>`.
- **Error handling**: Null, whitespace, or malformed JSON returns `"Invalid Json"` without appending `<style>`.

## Building & Testing

```bash
dotnet build -c Release
dotnet test -c Release
dotnet pack Json2HtmlTable.csproj -c Release
```

## License

Licensed under the [MIT License](LICENSE).
