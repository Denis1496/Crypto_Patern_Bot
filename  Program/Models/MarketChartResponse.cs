namespace CryptoPatternBot.Models;
using System.Text.Json.Serialization;

public class MarketChartResponse
{
    [JsonPropertyName("prices")]
    public List<List<double>> Prices { get; set; } = new();
}