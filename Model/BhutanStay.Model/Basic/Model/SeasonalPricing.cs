using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class SeasonalPricing : Business<SeasonalPricing>
{
    public static SeasonalPricing NewSeasonalPricing() => new();

    public string Name { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal PriceMultiplier { get; set; }
}