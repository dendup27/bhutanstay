using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("room_type")]
public partial class RoomType : BaseEntity
{
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("description"), MaxLength(1000)]
    public string Description { get; set; }
    
    [Column("base_capacity")]
    public int BaseCapacity { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
}

public class RoomTypeConfiguration : TypeConfiguration<RoomType>;