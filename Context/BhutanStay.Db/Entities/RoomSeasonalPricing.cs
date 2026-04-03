using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("room_seasonal_pricing")]
public partial class RoomSeasonalPricing : BaseEntity
{
    [Column("seasonal_pricing_id"), ForeignKey("SeasonalPricing")]
    public Guid SeasonalPricingId { get; set; }
    public virtual SeasonalPricing SeasonalPricing { get; set; }
    
    [Column("room_id"), ForeignKey("Room")]
    public Guid RoomId { get; set; }
    public virtual Room Room { get; set; }
    
    [Column("price")]
    public decimal Price { get; set; }
}

public class RoomSeasonalPricingConfiguration : TypeConfiguration<RoomSeasonalPricing>;