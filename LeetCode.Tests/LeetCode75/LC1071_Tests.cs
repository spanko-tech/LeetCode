using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC1071_Tests
{
    private readonly LC1071_GreatestCommonDivisorOfStrings _sut = new();

    [Theory]
    [InlineData("ABCABC", "ABC", "ABC")]
    [InlineData("ABABAB", "ABAB", "AB")]
    [InlineData("LEET", "CODE", "")]
    [InlineData("AAAAAB", "AAA", "")]
    [InlineData("ABC", "ABC", "ABC")]
    [InlineData("AAAAAA", "AA", "AA")]
    [InlineData("A", "A", "A")]
    [InlineData("ABABABAB", "ABAB", "ABAB")]
    [InlineData("XYZXYZ", "XYZXYZXYZ", "XYZ")]
    [InlineData("ABCD", "AB", "")]
    public void Run(string str1, string str2, string expected)
    {
        var result = _sut.Run(str1, str2);
        Assert.Equal(expected, result);
    }
}

