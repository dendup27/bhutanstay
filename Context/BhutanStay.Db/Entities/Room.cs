using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("room")]
public partial class Room : BaseEntity
{
    [Column("property_id"), ForeignKey("Property")]
    public Guid PropertyId { get; set; }
    public virtual Property Property { get; set; }
    
    [Column("room_type_id"), ForeignKey("RoomType")]
    public Guid RoomTypeId { get; set; }
    public virtual RoomType RoomType { get; set; }
    
    [Column("room_no"), MaxLength(50)]
    public string RoomNo { get; set; }
    
    [Column("floor"), MaxLength(50)]
    public string Floor { get; set; }
    
    [Column("capacity")]
    public int Capacity { get; set; }
    
    [Column("base_price")]
    public decimal BasePrise { get; set; }
    
    [Column("description"), MaxLength(500)]
    public string Description { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
    
    [Column("status_id")]
    public int StatusId { get; set; }
}

public class RoomConfiguration : TypeConfiguration<Room>;