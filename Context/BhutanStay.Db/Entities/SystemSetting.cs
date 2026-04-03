using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("system_setting")]
public partial class SystemSetting : BaseEntity
{
    [Column("room_no"), MaxLength(50)]
    public string Key { get; set; }
    
    [Column("valur"), MaxLength(50)]
    public string Value { get; set; }
    
    [Column("type_id")]
    public int TypeId { get; set; }
    
    [Column("category_id")]
    public int CategoryId { get; set; }
}

public class SystemSettingConfiguration : TypeConfiguration<SystemSetting>;