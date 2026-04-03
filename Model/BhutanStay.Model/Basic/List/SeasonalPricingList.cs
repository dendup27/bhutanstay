using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class SeasonalPricingList : BusinessList<SeasonalPricing>
{
    public static SeasonalPricingList NewSeasonalPricingList() => new();
}