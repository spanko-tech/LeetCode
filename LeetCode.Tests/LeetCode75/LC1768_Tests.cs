using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC1768_Tests
{
    private readonly LC1768_MergeStringsAlternately _sut = new();

    [Theory]
    [InlineData("abc", "pqr", "apbqcr")]
    [InlineData("ab", "pqrs", "apbqrs")]
    [InlineData("abcd", "pq", "apbqcd")]
    [InlineData("a", "b", "ab")]
    [InlineData("aaa", "b", "abaa")]
    [InlineData("a", "bbb", "abbb")]
    [InlineData("", "abc", "abc")]
    [InlineData("abc", "", "abc")]
    public void Run(string word1, string word2, string expected)
    {
        var result = _sut.Run(word1, word2);
        Assert.Equal(expected, result);
    }
}