namespace LeetCode.Helpers;

public class MathHelper
{
    public static int GCD(int a, int b)
    {
        return b == 0 ? a : GCD(b, a % b);
    }
}