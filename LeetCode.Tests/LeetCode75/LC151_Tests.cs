using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC151_Tests
{
    private readonly LC151_ReverseWordsInAString _sut = new();

    [Theory]
    [InlineData("the sky is blue", "blue is sky the")]
    [InlineData("  hello world  ", "world hello")]
    [InlineData("a good   example", "example good a")]
    [InlineData("single", "single")]
    [InlineData("   many     spaces   between words   ", "words between spaces many")]
    [InlineData("Bob Loves Alice", "Alice Loves Bob")]
    [InlineData("Alice does not even like bob", "bob like even not does Alice")]
    [InlineData("    ", "")]
    [InlineData("", "")]
    public void Run(string s, string expected)
    {
        var result = _sut.Run(s);
        Assert.Equal(expected, result);
    }
}

