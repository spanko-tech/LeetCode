using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC1431_Tests
{
    private readonly LC1431_KidsWithTheGreatestNumberOfCandies _sut = new();

    public static IEnumerable<object[]> RunData()
    {
        yield return new object[] { new[] { 2, 3, 5, 1, 3 }, 3, new[] { true, true, true, false, true } };
        yield return new object[] { new[] { 4, 2, 1, 1, 2 }, 1, new[] { true, false, false, false, false } };
        yield return new object[] { new[] { 12, 1, 12 }, 10, new[] { true, false, true } };
        yield return new object[] { new[] { 1, 1, 1 }, 0, new[] { true, true, true } };
        yield return new object[] { new[] { 5, 4, 3, 2, 1 }, 0, new[] { true, false, false, false, false } };
        yield return new object[] { new[] { 1, 2, 3 }, 100, new[] { true, true, true } };
    }

    [Theory]
    [MemberData(nameof(RunData))]
    public void Run(int[] candies, int extraCandies, bool[] expected)
    {
        var result = _sut.Run(candies, extraCandies);
        Assert.Equal(expected, result);
    }
}

