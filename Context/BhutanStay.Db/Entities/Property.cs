using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("property")]
public partial class Property : BaseEntity
{
    [Column("owner_id"), ForeignKey("Owner")]
    public Guid OwnerId { get; set; }
    public virtual Owner Owner { get; set; }
    
    [Column("property_type_id"), ForeignKey("PropertyType")]
    public Guid PropertyTypeId { get; set; }
    public virtual PropertyType PropertyType { get; set; }
    
    [Column("name"), MaxLength(250)]
    public string Name { get; set; }
    
    [Column("description"), MaxLength(1000)]
    public string Description { get; set; }
    
    [Column("address"), MaxLength(250)]
    public string Address { get; set; }
    
    [Column("city"), MaxLength(250)]
    public string City { get; set; }
    
    [Column("country"), MaxLength(250)]
    public string Country { get; set; }
    
    [Column("status_id")]
    public int StatusId { get; set; }
    
    [Column("icon"), MaxLength(250)]
    public string Icon { get; set; }
    
    [Column("rating")]
    public int Rating { get; set; }
    
    [Column("review_count")]
    public int ReviewCount { get; set; }
    
    [Column("commission_rate")]
    public decimal CommissionRate { get; set; }
    
    [Column("email_address"), MaxLength(50)]
    public string EmailAddress { get; set; }
    
    [Column("phone_no"), MaxLength(50)]
    public string PhoneNo { get; set; }
    
    [Column("checkin_date")]
    public DateTime? CheckinDate { get; set; }
    
    [Column("checkout_date")]
    public DateTime? CheckoutDate { get; set; }
    
    [Column("rejection_reason"), MaxLength(250)]
    public string RejectionReason { get; set; }
    
    [Column("approval_date")]
    public DateTime? ApprovalDate { get; set; }
    
    [Column("account_name"), MaxLength(100)]
    public string AccountName { get; set; }
    
    [Column("account_no"), MaxLength(15)]
    public string AccountNo { get; set; }
}

public class PropertyConfiguration : TypeConfiguration<Property>;