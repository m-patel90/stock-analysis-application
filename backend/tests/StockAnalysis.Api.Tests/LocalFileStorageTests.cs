using StockAnalysis.Api.Storage;
using Xunit;

namespace StockAnalysis.Api.Tests
{
    public class LocalFileStorageTests
    {
        [Theory]
        [InlineData("evil/..\\file.txt", "evil_.._file.txt")]
        [InlineData("a b c.txt", "a_b_c.txt")]
        [InlineData("report.pdf", "report.pdf")]
        public void SanitizeFileName_Should_Sanitize(string input, string expected)
        {
            var actual = LocalFileStorage.SanitizeFileName(input);
            Assert.Equal(expected, actual);
        }
    }
}
