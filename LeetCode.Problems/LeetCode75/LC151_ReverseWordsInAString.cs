using LeetCode.Helpers;

namespace LeetCode.Problems.LeetCode75;

public class LC151_ReverseWordsInAString
{
    public string Run(string s)
    {
        if (string.IsNullOrWhiteSpace(s))
            return string.Empty;

        char[] sChars = s.ToCharArray();
        int len = Trim(sChars);

        StringHelper.Reverse(sChars, 0, len - 1);

        int wordStart = 0;
        for (int i = 0; i <= len; i++)
        {
            if (i == len || sChars[i] == ' ')
            {
                StringHelper.Reverse(sChars, wordStart, i - 1);
                wordStart = i + 1;
            }
        }

        return new string(sChars, 0, len);
    }

    private int Trim(char[] chars)
    {
        int write = 0;
        int i = 0;

        while (i < chars.Length && chars[i] == ' ') 
            i++;
        
        while (i < chars.Length)
        {
            if (chars[i] != ' ')
                chars[write++] = chars[i++];
            else
            {
                chars[write++] = ' ';
                while (i < chars.Length && chars[i] == ' ') 
                    i++;
            }
        }
        
        if (write > 0 && chars[write - 1] == ' ') 
            write--;
        
        return write;
    }
}
