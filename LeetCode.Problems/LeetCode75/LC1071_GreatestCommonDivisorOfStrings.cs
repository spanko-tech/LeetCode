using LeetCode.Helpers;

namespace LeetCode.Problems.LeetCode75;

public class LC1071_GreatestCommonDivisorOfStrings
{
    public string Run(string str1, string str2)
    {
        if (str1 + str2 != str2 + str1)
            return string.Empty;
        int gcd = MathHelper.GCD(str1.Length, str2.Length);
        string result = str1.Substring(0, gcd);
        return result;
    }
}