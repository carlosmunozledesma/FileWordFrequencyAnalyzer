namespace FileWordFrequencyAnalyzer.Test
{
    public class WordCounterTests
    {
        [Fact]
        public void CountsWords_CaseInsensitive_And_Ignores_Punctuation()
        {
            var text = "Hello world, hello developer-world! Hello?";
            var c = new WordCounter();
            var result = c.CountWords(text);

            Assert.Equal(3, result["hello"]);
            Assert.Equal(2, result["world"]);
            Assert.Equal(1, result["developer"]);
        }

        [Fact]
        public void TopN_Returns_Correct_Order()
        {
            var test = "a a b c a b";
            var c = new WordCounter();
            var top = c.GetTopNWords(test, 2).ToList();
            Assert.Equal(("a", 3), top[0]);
            Assert.Equal(("b", 2), top[1]);
        }
    }
}
