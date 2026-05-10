using System.Text;

namespace LeetCode.Problems.LeetCode75;

public class LC1768_MergeStringsAlternately
{
    public string Run(string word1, string word2)
    {
        int longest = word1.Length > word2.Length ? word1.Length : word2.Length;
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < longest; i++)
        {
            if(i < word1.Length)
                result.Append(word1[i]);
            if(i < word2.Length)
                result.Append(word2[i]);
        }
        return result.ToString();
    }
}