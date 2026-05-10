using LeetCode.Problems.LeetCode75;

namespace LeetCode.Tests.LeetCode75;

public class LC605_Tests
{
    private readonly LC605_CanPlaceFlowers _sut = new();

    public static IEnumerable<object[]> RunData()
    {
        yield return new object[] { new[] { 1, 0, 0, 0, 1 }, 1, true };
        yield return new object[] { new[] { 1, 0, 0, 0, 1 }, 2, false };
        yield return new object[] { new[] { 0 }, 1, true };
        yield return new object[] { new[] { 0 }, 0, true };
        yield return new object[] { new[] { 1 }, 0, true };
        yield return new object[] { new[] { 1 }, 1, false };
        yield return new object[] { new[] { 0, 0, 0, 0, 0 }, 3, true };
        yield return new object[] { new[] { 0, 0 }, 1, true };
        yield return new object[] { new[] { 0, 0 }, 2, false };
        yield return new object[] { new[] { 0, 1, 0 }, 1, false };
        yield return new object[] { new[] { 1, 0, 0, 0 }, 1, true };
        yield return new object[] { new[] { 0, 0, 1, 0, 0 }, 2, true };
        yield return new object[] { new[] { 0, 0, 1, 0, 0 }, 3, false };
        yield return new object[] { new[] { 1, 0, 1, 0, 1, 0, 1 }, 1, false };
    }

    [Theory]
    [MemberData(nameof(RunData))]
    public void Run(int[] flowerbed, int n, bool expected)
    {
        var result = _sut.Run(flowerbed, n);
        Assert.Equal(expected, result);
    }
}

