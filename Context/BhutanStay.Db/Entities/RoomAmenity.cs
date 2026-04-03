using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("room_amenity")]
public partial class RoomAmenity : BaseEntity
{
    [Column("room_id"), ForeignKey("Room")]
    public Guid RoomId { get; set; }
    public virtual Room Room { get; set; }
    
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("description"), MaxLength(500)]
    public string Description { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
}

public class RoomAmenityConfiguration : TypeConfiguration<RoomAmenity>;