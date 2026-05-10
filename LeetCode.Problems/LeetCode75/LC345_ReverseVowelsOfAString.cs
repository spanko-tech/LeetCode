using System.Diagnostics;
using LeetCode.Helpers;

namespace LeetCode.Problems.LeetCode75;

public class LC345_ReverseVowelsOfAString
{
    public string Run(string s)
    {
        if(String.IsNullOrEmpty(s))
            return String.Empty;
        
        int left = 0;
        int right = s.Length - 1;
        char[] sChars = s.ToCharArray();
        while (left < right)
        {
            bool leftVowel = StringHelper.IsVowel(sChars[left]);
            bool rightVowel = StringHelper.IsVowel(sChars[right]);
            if (leftVowel && rightVowel)
            {
                (sChars[left], sChars[right]) = (sChars[right], sChars[left]);
                left++;
                right--;
            }
            else
            {
                if(!leftVowel)
                    left++;
                if(!rightVowel)
                    right--;
            }
        }
        return new  string(sChars);
    }
}

