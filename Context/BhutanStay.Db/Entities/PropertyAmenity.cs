using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("property_amenity")]
public partial class PropertyAmenity : BaseEntity
{
    [Column("property_id"), ForeignKey("Property")]
    public Guid PropertyId { get; set; }
    public virtual Property Property { get; set; }
    
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("description"), MaxLength(500)]
    public string Description { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
}

public class PropertyAmenityConfiguration : TypeConfiguration<PropertyAmenity>;