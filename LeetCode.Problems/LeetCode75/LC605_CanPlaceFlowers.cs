namespace LeetCode.Problems.LeetCode75;

public class LC605_CanPlaceFlowers
{
    public bool Run(int[] flowerbed, int n)
    {
        for (int i = 0; i < flowerbed.Length && n > 0; i++)
        {
            if (flowerbed[i] == 1)
                continue;

            bool leftEmpty = i == 0 || flowerbed[i - 1] == 0;
            bool rightEmpty = i == flowerbed.Length - 1 || flowerbed[i + 1] == 0;

            if (leftEmpty && rightEmpty)
            {
                flowerbed[i] = 1;
                n--;
                i++;
            }
        }

        return n == 0;
    }
}

