using CryptoPatternBot.Models;

namespace CryptoPatternBot.Services;

public class TradeCalculator
{
    public double CalculateMatchPercentage(
        List<PricePoint> prices,
        PatternResult pattern)
    {
        if (!pattern.IsFound)
            return 0;

        decimal min1 = prices[pattern.FirstBottomIndex].Price;
        decimal min2 = prices[pattern.SecondBottomIndex].Price;
        decimal maxBetween = prices[pattern.PeakIndex].Price;

        decimal idealMax = min1 * 1.10m;

        double minDiff = (double)(Math.Abs(min1 - min2) / min1);
        double maxDiff = (double)(Math.Abs(maxBetween - idealMax) / idealMax);

        double match = 100 * (1 - (minDiff + maxDiff) / 2);

        return Math.Max(0, match);
    }

    public void CalculateTradeLevels(
        List<PricePoint> prices,
        PatternResult pattern)
    {
        if (!pattern.IsFound)
            return;

        decimal maxBetween = prices[pattern.PeakIndex].Price;
        decimal secondBottom = prices[pattern.SecondBottomIndex].Price;

        for (int i = pattern.SecondBottomIndex + 1; i < prices.Count; i++)
        {
            if (prices[i].Price > maxBetween)
            {
                pattern.EntryPrice = prices[i].Price;

                pattern.TargetPrice =
                    maxBetween + (maxBetween - secondBottom);

                return;
            }
        }
    }
}