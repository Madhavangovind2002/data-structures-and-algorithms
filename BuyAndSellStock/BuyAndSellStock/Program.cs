using System;
namespace BuyAndSellStock;
public class BuyAndSellStock
{
    public static void Main()
    {
        int[] prices = [1, 2];
        BuyAndSellStock solution = new BuyAndSellStock();
        int result = solution.MaxProfitTwoPointerApproach(prices);
        Console.WriteLine("Maximum Profit: " + result);
    }
    public int MaxProfit(int[] prices)
    {
        //In this method we are using the 2 for loop to claculate the profit of the particular on the each and every day. 
        // So we take the first loop to buy the stock and second loop to sell the stock and calculate price on the each of the day .
        int maxProfit = 0;
        for (int i=0;i<prices.Length;i++)
        {
            for(int j = i + 1; j < prices.Length; j++)
            {
                int currentProfit = Math.Abs(prices[j] - prices[i]);
                if (prices[j] > prices[i] && currentProfit>maxProfit)
                {
                    maxProfit = currentProfit;
                }
            }
        }
        return maxProfit;
    }

    public int MaxProfitTwoPointerApproach(int[] prices)
    {
        int startIndex = 0;
        int endIndex = startIndex+1;
        int profit = 0;
        while (startIndex < prices.Length - 1)
        {
            if (prices[startIndex] > prices[endIndex] && endIndex<prices.Length)
            {
                endIndex++;
            }
            else if (prices[startIndex] < prices[endIndex] && prices[endIndex] - prices[startIndex]>profit && endIndex<=prices.Length-1)
            {
                profit = prices[endIndex] - prices[startIndex];
                endIndex++;
            }
            else
            {
                endIndex++;
            }
            if (endIndex >= prices.Length - 1)
            {
                if (endIndex==prices.Length-1)
                {
                    if(prices[startIndex] < prices[endIndex] && prices[endIndex] - prices[startIndex] > profit)
                        profit = prices[endIndex] - prices[startIndex];
                }
                startIndex++;
                endIndex = startIndex + 1;
            }
        }
        return profit;
    }
}