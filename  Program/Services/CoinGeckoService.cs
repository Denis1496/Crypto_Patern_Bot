namespace CryptoPatternBot.Services;
using System.Text.Json;
using CryptoPatternBot.Models;

public class CoinGeckoService
{
    private readonly HttpClient _httpClient;

    public CoinGeckoService(HttpClient client, string apiKey)
    {
        _httpClient = client;

        _httpClient.DefaultRequestHeaders.Add(
            "x-cg-demo-api-key",
            apiKey);

        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "CryptoPatternBot/1.0");
    }

    public async Task<List<PricePoint>> GetPricesAsync(string coin)
    {
        string url = $"https://api.coingecko.com/api/v3/coins/bitcoin/market_chart?vs_currency=usd&days=30&interval=daily";

        Console.WriteLine(url);

        HttpResponseMessage response = await _httpClient.GetAsync(url);

        string json = await response.Content.ReadAsStringAsync();

        Console.WriteLine(json);

        response.EnsureSuccessStatusCode();

        MarketChartResponse? result =
            JsonSerializer.Deserialize<MarketChartResponse>(json);

        List<PricePoint> prices = new();

        if (result?.Prices == null)
            return prices;


        foreach (var item in result.Prices)
        {
            prices.Add(new PricePoint
            {
                Time = DateTimeOffset
                    .FromUnixTimeMilliseconds((long)item[0])
                    .DateTime,

                Price = (decimal)item[1]
            });
        }

        return prices;
    }
}