using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("user_role")]
public partial class UserRole : BaseEntity
{
    [Column("user_id"), ForeignKey("User")]
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    
    [Column("role_id")]
    public int RoleId { get; set; }
}

public class UserRoleConfiguration : TypeConfiguration<UserRole>;