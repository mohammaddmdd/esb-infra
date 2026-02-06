using JsonConfigFileBuilder.Codes;
using System.Text.RegularExpressions;
using Xunit;

namespace JsonConfigBuilder.Tests
{
    public class FileGeneratorTests
    {
        [Fact]
        public void When_GenerateJsonContent_Called_The_generated_Result_Should_Be_Equal_To_Expected_Result()
        {
            var generated = new FileGenerator().GenerateJsonContent(FileContentProvider.ProvideNewContent(), FileContentProvider.ProvideLiveContent());

            var expected = FileContentProvider.ProvideExpectedContent();

            Assert.Equal(PrepareToComapre(expected), PrepareToComapre(generated));
        }

        private string PrepareToComapre(string content)
        {
            return Regex.Replace(content, @"\s+", string.Empty);
        }
    }
}
