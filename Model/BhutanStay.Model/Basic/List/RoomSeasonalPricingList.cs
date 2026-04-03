using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class RoomSeasonalPricingList : BusinessList<RoomSeasonalPricing>
{
    public static RoomSeasonalPricingList NewRoomSeasonalPricingList() => new();
}