namespace LeetCode.Problems.LeetCode75;

public class LC1431_KidsWithTheGreatestNumberOfCandies
{
    public IList<bool> Run(int[] candies, int extraCandies)
    {
        List<bool> result = new List<bool>();
        int maxCandies = candies.Max();
        for(int i = 0; i < candies.Length; i++)
        {
            if(candies[i] + extraCandies >= maxCandies)
                result.Add(true);
            else
                result.Add(false);
        }
        return result;
    }
}

