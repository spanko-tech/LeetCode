using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC345_Tests
{
    private readonly LC345_ReverseVowelsOfAString _sut = new();

    public static IEnumerable<object[]> RunData()
    {
        yield return new object[] { "IceCreAm", "AceCreIm" };
        yield return new object[] { "leetcode", "leotcede" };
        yield return new object[] { "aA", "Aa" };
        yield return new object[] { "AEIOU", "UOIEA" };
        yield return new object[] { "bcdfg", "bcdfg" };
        yield return new object[] { "a", "a" };
        yield return new object[] { "", "" };
        yield return new object[] { ".,!?", ".,!?" };
        yield return new object[] { "race car", "race car" };
        yield return new object[] { "hello world", "hollo werld" };
        yield return new object[] { "AaEeIiOoUu", "uUoOiIeEaA" };
    }

    [Theory]
    [MemberData(nameof(RunData))]
    public void Run(string s, string expected)
    {
        var result = _sut.Run(s);
        Assert.Equal(expected, result);
    }
}


