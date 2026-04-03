using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("tokendata")]
public partial class TokenData : BaseEntity
{
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("refresh_token")]
    public string RefreshToken { get; set; }

    [Column("refresh_token_expiry_date")]
    public DateTime RefreshTokenExpiryDate { get; set; }

    [Column("access_token_expiry_date")]
    public DateTime AccessTokenExpiryDate { get; set; }
}

public class TokenDataConfiguration : TypeConfiguration<TokenData>;