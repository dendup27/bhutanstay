using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class BookingDto : BaseDto
{
    public int BookingNo { get; set; }
    public string BookingCode { get; set; }
    public Guid UserId { get; set; }
    public Guid RoomId { get; set; }
    public DateTime? CheckinDate { get; set; }
    public DateTime? CheckoutDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal AmountPaid { get; set; }
    public int PaymentStatusId { get; set; }
    public string JournalNo { get; set; }
    public int StatusId { get; set; }
    
    public string PropertyName { get; set; }
    public string RoomNo { get; set; }
    public string UserName { get; set; }
}