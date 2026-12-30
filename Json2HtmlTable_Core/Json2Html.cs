using System.Net;
using System.Text;
using System.Text.Json;

namespace Json2HtmlTable_Core
{
	/// <summary>
	/// Converts JSON strings into HTML table markup.
	/// </summary>
	public class Json2Html
	{
		private const string InvalidJsonResult = "Invalid Json";
		private const string DefaultStyleTag = "<style>table,td,th{border:1px solid #000;border-collapse:collapse;padding:0;margin:0}table table{border-style:hidden;width:100%}td,th{padding: 1px;}</style>";

		/// <summary>
		/// Converts a JSON string into an HTML <c>&lt;table&gt;</c> representation.
		/// </summary>
		/// <param name="jsonTxt">The JSON string to convert. Supports trailing commas and comments.</param>
		/// <param name="setDefaultStyle">
		/// When <see langword="true"/>, appends a default <c>&lt;style&gt;</c> block to valid HTML output.
		/// </param>
		/// <returns>
		/// An HTML table string representing the JSON structure, or <c>"Invalid Json"</c> if
		/// <paramref name="jsonTxt"/> is null, whitespace, or invalid JSON.
		/// </returns>
		public string GetJson2Html(string jsonTxt, bool setDefaultStyle = false)
		{
			if (string.IsNullOrWhiteSpace(jsonTxt))
			{
				return InvalidJsonResult;
			}

			var htmlTable = new StringBuilder();

			try
			{
				var readerOptionsDoc = new JsonDocumentOptions
				{
					AllowTrailingCommas = true,
					CommentHandling = JsonCommentHandling.Skip
				};

				using var jsonObj = JsonDocument.Parse(jsonTxt, readerOptionsDoc);
				ProcessRootElement(jsonObj.RootElement, htmlTable);
			}
			catch (JsonException)
			{
				return InvalidJsonResult;
			}

			if (setDefaultStyle)
			{
				htmlTable.Append(DefaultStyleTag);
			}

			return htmlTable.ToString();
		}

		private static void ProcessRootElement(JsonElement root, StringBuilder htmlTable)
		{
			if (root.ValueKind == JsonValueKind.Object)
			{
				if (!ProcessObject(root, htmlTable))
				{
					htmlTable.Append("<table></table>");
				}
				return;
			}

			if (root.ValueKind == JsonValueKind.Array)
			{
				if (!ProcessArray(root, htmlTable))
				{
					htmlTable.Append("<table></table>");
				}
				return;
			}

			htmlTable.Append("<table><tr>");
			AppendPrimitiveCell(root, htmlTable);
			htmlTable.Append("</tr></table>");
		}

		private static void ProcessCellValue(JsonElement jsonElement, StringBuilder htmlTable)
		{
			switch (jsonElement.ValueKind)
			{
				case JsonValueKind.Object:
					htmlTable.Append("<td>");
					ProcessObject(jsonElement, htmlTable);
					htmlTable.Append("</td>");
					break;
				case JsonValueKind.Array:
					htmlTable.Append("<td>");
					ProcessArray(jsonElement, htmlTable);
					htmlTable.Append("</td>");
					break;
				default:
					AppendPrimitiveCell(jsonElement, htmlTable);
					break;
			}
		}

		private static void AppendPrimitiveCell(JsonElement jsonElement, StringBuilder htmlTable)
		{
			switch (jsonElement.ValueKind)
			{
				case JsonValueKind.String:
					htmlTable.Append("<td>")
						.Append(WebUtility.HtmlEncode(jsonElement.GetString() ?? string.Empty))
						.Append("</td>");
					break;
				case JsonValueKind.Number:
				case JsonValueKind.True:
				case JsonValueKind.False:
					htmlTable.Append("<td>")
						.Append(jsonElement.GetRawText())
						.Append("</td>");
					break;
				case JsonValueKind.Null:
					htmlTable.Append("<td>null</td>");
					break;
				default:
					htmlTable.Append("<td></td>");
					break;
			}
		}

		private static bool ProcessObject(JsonElement jsonElementObject, StringBuilder htmlTable)
		{
			bool hasProperties = false;

			foreach (var property in jsonElementObject.EnumerateObject())
			{
				if (property.Value.ValueKind == JsonValueKind.Undefined)
				{
					continue;
				}

				if (!hasProperties)
				{
					htmlTable.Append("<table>");
					hasProperties = true;
				}

				htmlTable.Append("<tr><th>")
					.Append(WebUtility.HtmlEncode(property.Name))
					.Append("</th>");

				ProcessCellValue(property.Value, htmlTable);

				htmlTable.Append("</tr>");
			}

			if (hasProperties)
			{
				htmlTable.Append("</table>");
			}

			return hasProperties;
		}

		private static bool ProcessArray(JsonElement jsonElementArray, StringBuilder htmlTable)
		{
			if (jsonElementArray.GetArrayLength() == 0)
			{
				return false;
			}

			if (TryProcessObjectArray(jsonElementArray, htmlTable))
			{
				return true;
			}

			htmlTable.Append("<table><tr>");
			foreach (var element in jsonElementArray.EnumerateArray())
			{
				ProcessCellValue(element, htmlTable);
			}
			htmlTable.Append("</tr></table>");

			return true;
		}

		private static bool TryProcessObjectArray(JsonElement jsonElementArray, StringBuilder htmlTable)
		{
			var headers = new List<string>();
			var seenHeaders = new HashSet<string>(StringComparer.Ordinal);

			foreach (var element in jsonElementArray.EnumerateArray())
			{
				if (element.ValueKind != JsonValueKind.Object)
				{
					return false;
				}

				foreach (var property in element.EnumerateObject())
				{
					if (property.Value.ValueKind != JsonValueKind.Undefined && seenHeaders.Add(property.Name))
					{
						headers.Add(property.Name);
					}
				}
			}

			if (headers.Count == 0)
			{
				return false;
			}

			htmlTable.Append("<table><thead><tr>");
			foreach (var header in headers)
			{
				htmlTable.Append("<th>")
					.Append(WebUtility.HtmlEncode(header))
					.Append("</th>");
			}
			htmlTable.Append("</tr></thead><tbody>");

			foreach (var element in jsonElementArray.EnumerateArray())
			{
				htmlTable.Append("<tr>");
				foreach (var header in headers)
				{
					if (element.TryGetProperty(header, out var value) && value.ValueKind != JsonValueKind.Undefined)
					{
						ProcessCellValue(value, htmlTable);
					}
					else
					{
						htmlTable.Append("<td></td>");
					}
				}
				htmlTable.Append("</tr>");
			}

			htmlTable.Append("</tbody></table>");
			return true;
		}
	}
}