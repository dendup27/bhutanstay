using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("property_type")]
public partial class PropertyType : BaseEntity
{
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("description"), MaxLength(1000)]
    public string Description { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
}

public class PropertyTypeConfiguration : TypeConfiguration<PropertyType>;