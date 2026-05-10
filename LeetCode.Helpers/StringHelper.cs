namespace LeetCode.Helpers;

public class StringHelper
{
    public static void Reverse(char[] chars, int left, int right)
    {
        while (left < right)
        {
            (chars[left], chars[right]) = (chars[right], chars[left]);
            left++;
            right--;
        }
    }
    
    public static bool IsVowel(char c)
    {
        return c switch
        {
            'a' or 'e' or 'i' or 'o' or 'u' or 'A' or 'E' or 'I' or 'O' or 'U' => true,
            _ => false
        };
    }
}