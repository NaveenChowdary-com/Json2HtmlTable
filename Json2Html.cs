using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Json2HtmlTable
{
    /// <summary>
    /// Converts JSON strings into HTML table markup using Newtonsoft.Json.
    /// </summary>
    public class Json2Html
    {
        private const string InvalidJsonResult = "Invalid Json";
        private const string DefaultStyleTag = "<style>table,td,th{border:1px solid #000;border-collapse:collapse;padding:0;margin:0}table table{border-style:hidden;width:100%}td,th{padding: 1px;}</style>";

        private static readonly JsonLoadSettings LoadSettings = new JsonLoadSettings
        {
            CommentHandling = CommentHandling.Ignore,
            LineInfoHandling = LineInfoHandling.Ignore
        };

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

            JToken root;
            try
            {
                root = ParseJson(jsonTxt);
            }
            catch (JsonException)
            {
                return InvalidJsonResult;
            }

            var htmlTable = new StringBuilder();
            ProcessRootElement(root, htmlTable);

            if (setDefaultStyle)
            {
                htmlTable.Append(DefaultStyleTag);
            }

            return htmlTable.ToString();
        }

        private static JToken ParseJson(string jsonTxt)
        {
            using (var stringReader = new StringReader(jsonTxt))
            using (var jsonReader = new JsonTextReader(stringReader))
            {
                jsonReader.DateParseHandling = DateParseHandling.None;
                jsonReader.FloatParseHandling = FloatParseHandling.Decimal;

                JToken token = JToken.Load(jsonReader, LoadSettings);

                if (jsonReader.Read())
                {
                    throw new JsonReaderException("Additional text encountered after finished reading JSON content.");
                }

                return token;
            }
        }

        private static void ProcessRootElement(JToken root, StringBuilder htmlTable)
        {
            if (root.Type == JTokenType.Object)
            {
                if (!ProcessObject((JObject)root, htmlTable))
                {
                    htmlTable.Append("<table></table>");
                }
                return;
            }

            if (root.Type == JTokenType.Array)
            {
                if (!ProcessArray((JArray)root, htmlTable))
                {
                    htmlTable.Append("<table></table>");
                }
                return;
            }

            htmlTable.Append("<table><tr>");
            AppendPrimitiveCell(root, htmlTable);
            htmlTable.Append("</tr></table>");
        }

        private static void ProcessCellValue(JToken token, StringBuilder htmlTable)
        {
            switch (token.Type)
            {
                case JTokenType.Object:
                    htmlTable.Append("<td>");
                    ProcessObject((JObject)token, htmlTable);
                    htmlTable.Append("</td>");
                    break;
                case JTokenType.Array:
                    htmlTable.Append("<td>");
                    ProcessArray((JArray)token, htmlTable);
                    htmlTable.Append("</td>");
                    break;
                default:
                    AppendPrimitiveCell(token, htmlTable);
                    break;
            }
        }

        private static void AppendPrimitiveCell(JToken token, StringBuilder htmlTable)
        {
            switch (token.Type)
            {
                case JTokenType.String:
                    htmlTable.Append("<td>")
                        .Append(WebUtility.HtmlEncode(token.Value<string>() ?? string.Empty))
                        .Append("</td>");
                    break;
                case JTokenType.Integer:
                case JTokenType.Float:
                    htmlTable.Append("<td>")
                        .Append(FormatNumber((JValue)token))
                        .Append("</td>");
                    break;
                case JTokenType.Boolean:
                    htmlTable.Append("<td>")
                        .Append(token.Value<bool>() ? "true" : "false")
                        .Append("</td>");
                    break;
                case JTokenType.Null:
                    htmlTable.Append("<td>null</td>");
                    break;
                default:
                    htmlTable.Append("<td></td>");
                    break;
            }
        }

        private static string FormatNumber(JValue value)
        {
            if (value.Value is IFormattable formattable)
            {
                return formattable.ToString(null, CultureInfo.InvariantCulture);
            }

            return value.ToString(CultureInfo.InvariantCulture);
        }

        private static bool ProcessObject(JObject jObject, StringBuilder htmlTable)
        {
            bool hasProperties = false;

            foreach (JProperty property in jObject.Properties())
            {
                if (property.Value.Type == JTokenType.Undefined)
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

        private static bool ProcessArray(JArray jArray, StringBuilder htmlTable)
        {
            if (jArray.Count == 0)
            {
                return false;
            }

            if (TryProcessObjectArray(jArray, htmlTable))
            {
                return true;
            }

            htmlTable.Append("<table><tr>");
            foreach (JToken element in jArray)
            {
                ProcessCellValue(element, htmlTable);
            }
            htmlTable.Append("</tr></table>");

            return true;
        }

        private static bool TryProcessObjectArray(JArray jArray, StringBuilder htmlTable)
        {
            var headers = new List<string>();
            var seenHeaders = new HashSet<string>(StringComparer.Ordinal);

            foreach (JToken element in jArray)
            {
                if (element.Type != JTokenType.Object)
                {
                    return false;
                }

                foreach (JProperty property in ((JObject)element).Properties())
                {
                    if (property.Value.Type != JTokenType.Undefined && seenHeaders.Add(property.Name))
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
            foreach (string header in headers)
            {
                htmlTable.Append("<th>")
                    .Append(WebUtility.HtmlEncode(header))
                    .Append("</th>");
            }
            htmlTable.Append("</tr></thead><tbody>");

            foreach (JToken element in jArray)
            {
                var jObject = (JObject)element;
                htmlTable.Append("<tr>");
                foreach (string header in headers)
                {
                    JToken? value = jObject[header];
                    if (value != null && value.Type != JTokenType.Undefined)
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
