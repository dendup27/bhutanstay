using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class RoomSeasonalPricingDto : BaseDto
{
    public Guid SeasonalPricingId { get; set; }
    public Guid RoomId { get; set; }
    public decimal Price { get; set; }
}