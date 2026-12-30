using System.Globalization;
using Xunit;

namespace Json2HtmlTable.Tests
{
    public class Json2HtmlTests
    {
        private const string DefaultStyleTag =
            "<style>table,td,th{border:1px solid #000;border-collapse:collapse;padding:0;margin:0}table table{border-style:hidden;width:100%}td,th{padding: 1px;}</style>";

        [Fact]
        public void SimpleObject_RendersKeyValueTableWithTh()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"name\":\"Alice\",\"age\":30}");

            Assert.Equal("<table><tr><th>name</th><td>Alice</td></tr><tr><th>age</th><td>30</td></tr></table>", html);
        }

        [Fact]
        public void RepeatedCalls_AreStateless()
        {
            var converter = new Json2Html();
            var first = converter.GetJson2Html("{\"a\":1}");
            var second = converter.GetJson2Html("{\"b\":2}");

            Assert.Equal("<table><tr><th>a</th><td>1</td></tr></table>", first);
            Assert.Equal("<table><tr><th>b</th><td>2</td></tr></table>", second);
        }

        [Fact]
        public void HtmlEncoding_EscapesKeysAndValuesToPreventXss()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"<b>key</b>\":\"<script>alert('x&y')</script>\"}");

            Assert.DoesNotContain("<script>", html);
            Assert.DoesNotContain("<b>key</b>", html);
            Assert.Contains("<th>&lt;b&gt;key&lt;/b&gt;</th>", html);
            Assert.Contains("<td>&lt;script&gt;alert(&#39;x&amp;y&#39;)&lt;/script&gt;</td>", html);
        }

        [Fact]
        public void NumberPrecision_AndCultureInvariance_AndBooleans()
        {
            var originalCulture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = new CultureInfo("de-DE");
                var converter = new Json2Html();
                var html = converter.GetJson2Html("{\"price\":12345.67890,\"big\":99999999999999999999,\"flagT\":true,\"flagF\":false,\"empty\":null}");

                Assert.Equal(
                    "<table><tr><th>price</th><td>12345.67890</td></tr><tr><th>big</th><td>99999999999999999999</td></tr><tr><th>flagT</th><td>true</td></tr><tr><th>flagF</th><td>false</td></tr><tr><th>empty</th><td>null</td></tr></table>",
                    html);
            }
            finally
            {
                CultureInfo.CurrentCulture = originalCulture;
            }
        }

        [Theory]
        [InlineData("\"hello\"", "<table><tr><td>hello</td></tr></table>")]
        [InlineData("42", "<table><tr><td>42</td></tr></table>")]
        [InlineData("true", "<table><tr><td>true</td></tr></table>")]
        [InlineData("false", "<table><tr><td>false</td></tr></table>")]
        [InlineData("null", "<table><tr><td>null</td></tr></table>")]
        public void RootPrimitives_AreWrappedInTableRow(string json, string expected)
        {
            var converter = new Json2Html();
            Assert.Equal(expected, converter.GetJson2Html(json));
        }

        [Theory]
        [InlineData("{}", "<table></table>")]
        [InlineData("[]", "<table></table>")]
        public void EmptyRootContainers_RenderEmptyTable(string json, string expected)
        {
            var converter = new Json2Html();
            Assert.Equal(expected, converter.GetJson2Html(json));
        }

        [Fact]
        public void NestedEmptyContainers_RenderEmptyTd()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"obj\":{},\"arr\":[]}");

            Assert.Equal("<table><tr><th>obj</th><td></td></tr><tr><th>arr</th><td></td></tr></table>", html);
        }

        [Fact]
        public void ArrayOfPrimitives_RendersSingleRowTable()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("[1,\"two\",true,null]");

            Assert.Equal("<table><tr><td>1</td><td>two</td><td>true</td><td>null</td></tr></table>", html);
        }

        [Fact]
        public void UniformArrayOfObjects_RendersTabularTheadAndTbody()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("[{\"id\":1,\"name\":\"A\"},{\"id\":2,\"name\":\"B\"}]");

            Assert.Equal(
                "<table><thead><tr><th>id</th><th>name</th></tr></thead><tbody><tr><td>1</td><td>A</td></tr><tr><td>2</td><td>B</td></tr></tbody></table>",
                html);
        }

        [Fact]
        public void SparseArrayOfObjects_RendersUnionHeadersAndEmptyCells()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("[{\"id\":1,\"name\":\"A\"},{\"id\":2,\"role\":\"Admin\"}]");

            Assert.Equal(
                "<table><thead><tr><th>id</th><th>name</th><th>role</th></tr></thead><tbody><tr><td>1</td><td>A</td><td></td></tr><tr><td>2</td><td></td><td>Admin</td></tr></tbody></table>",
                html);
        }

        [Fact]
        public void NestedObjectsAndArrays_RenderNestedTables()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"user\":{\"name\":\"Alice\",\"tags\":[\"dev\",\"net\"]}}");

            Assert.Equal(
                "<table><tr><th>user</th><td><table><tr><th>name</th><td>Alice</td></tr><tr><th>tags</th><td><table><tr><td>dev</td><td>net</td></tr></table></td></tr></table></td></tr></table>",
                html);
        }

        [Fact]
        public void DateStrings_ArePreservedVerbatim()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"created\":\"2026-12-30T13:36:13Z\"}");

            Assert.Equal("<table><tr><th>created</th><td>2026-12-30T13:36:13Z</td></tr></table>", html);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("{invalid")]
        [InlineData("{\"a\":1} trailing")]
        public void InvalidOrEmptyJson_ReturnsInvalidJsonWithoutStyle(string? json)
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html(json!, setDefaultStyle: true);

            Assert.Equal("Invalid Json", html);
            Assert.DoesNotContain("<style>", html);
        }

        [Fact]
        public void SetDefaultStyleTrue_AppendsDefaultStyleTag()
        {
            var converter = new Json2Html();
            var html = converter.GetJson2Html("{\"a\":1}", setDefaultStyle: true);

            Assert.Equal("<table><tr><th>a</th><td>1</td></tr></table>" + DefaultStyleTag, html);
        }

        [Fact]
        public void TrailingCommasAndComments_AreSupported()
        {
            var converter = new Json2Html();
            var json = "{\n  // single-line comment\n  \"name\": \"Alice\", /* block comment */\n  \"items\": [1, 2,],\n}";
            var html = converter.GetJson2Html(json);

            Assert.Equal(
                "<table><tr><th>name</th><td>Alice</td></tr><tr><th>items</th><td><table><tr><td>1</td><td>2</td></tr></table></td></tr></table>",
                html);
        }
    }
}
