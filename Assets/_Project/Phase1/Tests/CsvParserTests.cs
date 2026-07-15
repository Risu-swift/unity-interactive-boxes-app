using NUnit.Framework;

namespace Level1.Phase1.Tests
{
    public class CsvParserTests
    {
        [Test]
        public void Skips_Header()
        {
            var map = CsvParser.ParseIdText("id,text\nA,hello");
            Assert.IsFalse(map.ContainsKey("id"));
            Assert.AreEqual("hello", map["A"]);
        }

        [Test]
        public void Quoted_Field_With_Comma_And_Newline_Is_One_Value()
        {
            var csv = "id,text\nR,\"line one, still one\nsecond line\"";
            var map = CsvParser.ParseIdText(csv);
            Assert.AreEqual("line one, still one\nsecond line", map["R"]);
        }

        [Test]
        public void Escaped_Quotes_Unescape()
        {
            var csv = "id,text\nQ,\"she said \"\"hi\"\"\"";
            var map = CsvParser.ParseIdText(csv);
            Assert.AreEqual("she said \"hi\"", map["Q"]);
        }

        [Test]
        public void Multiple_Rows_And_CRLF()
        {
            var map = CsvParser.ParseIdText("id,text\r\nA,one\r\nB,two\r\n");
            Assert.AreEqual("one", map["A"]);
            Assert.AreEqual("two", map["B"]);
            Assert.AreEqual(2, map.Count);
        }

        [Test]
        public void Trailing_Newline_Does_Not_Add_Empty_Row()
        {
            var map = CsvParser.ParseIdText("id,text\nA,one\n");
            Assert.AreEqual(1, map.Count);
        }
    }
}
