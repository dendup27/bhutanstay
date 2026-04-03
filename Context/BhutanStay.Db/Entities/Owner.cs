using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("owner")]
public partial class Owner : BaseEntity
{
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("email"), MaxLength(50)]
    public string Email { get; set; }
    
    [Column("phone_no"), MaxLength(50)]
    public string PhoneNo { get; set; }
    
    [Column("address"), MaxLength(500)]
    public string Address { get; set; }
    
    [Column("avatar_url")]
    public string AvatarUrl { get; set; }
    
    [Column("status_id")]
    public int StatusId { get; set; }
    
    [Column("document_url")]
    public string DocumentUrl { get; set; }
    
    [Column("rejection_reason"), MaxLength(500)]
    public string RejectionReason { get; set; }
    
    [Column("verification_date")]
    public DateTime VerificationDate { get; set; }
}

public class OwnerConfiguration : TypeConfiguration<Owner>;