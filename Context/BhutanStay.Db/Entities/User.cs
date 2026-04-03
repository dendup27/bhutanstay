using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("user")]
public partial class User : BaseEntity
{
    [Column("asp_net_user_id")]
    public Guid AspNetUserId { get; set; }
    
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("email"), MaxLength(50)]
    public string Email { get; set; }
    
    [Column("phone_no"), MaxLength(50)]
    public string PhoneNo { get; set; }
    
    [Column("avatar_url"), MaxLength(1000)]
    public string AvatarUrl { get; set; }
    
    [Column("last_login_date")]
    public DateTime LastLoginDate { get; set; }
}

public class UserConfiguration : TypeConfiguration<User>;