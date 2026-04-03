using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BhutanStay.Db.Entities;

[Table("booking")]
public partial class Booking : BaseEntity
{
    [Column("booking_no")]
    public int BookingNo { get; set; }
    
    [Column("booking_code"), MaxLength(50)]
    public string BookingCode { get; set; }
    
    [Column("user_id"), ForeignKey("User")]
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
    
    [Column("room_id"), ForeignKey("Room")]
    public Guid RoomId { get; set; }
    public virtual Room Room { get; set; }
    
    [Column("checkin_date")]
    public DateTime? CheckinDate { get; set; }
    
    [Column("checkout_date")]
    public DateTime? CheckoutDate { get; set; }
    
    [Column("total_amount")]
    public decimal TotalAmount { get; set; }
    
    [Column("amount_paid")]
    public decimal AmountPaid { get; set; }
    
    [Column("payment_status_id")]
    public int PaymentStatusId { get; set; }
    
    [Column("journal_no"), MaxLength(100)]
    public string JournalNo { get; set; }
    
    [Column("status_id")]
    public int StatusId { get; set; }
}

public class BookingConfiguration : TypeConfiguration<Booking>;