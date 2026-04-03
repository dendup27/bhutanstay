using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("seasonal_pricing")]
public partial class SeasonalPricing : BaseEntity
{
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("start_date")]
    public DateTime StartDate { get; set; }
    
    [Column("end_date")]
    public DateTime EndDate { get; set; }
    
    [Column("price_multiplier")]
    public decimal PriceMultiplier { get; set; }
}

public class SeasonalPricingConfiguration : TypeConfiguration<SeasonalPricing>;