using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class RoomSeasonalPricing : Business<RoomSeasonalPricing>
{
    public static RoomSeasonalPricing NewRoomSeasonalPricing() => new();

    public Guid SeasonalPricingId { get; set; }
    public Guid RoomId { get; set; }
    public decimal Price { get; set; }
}