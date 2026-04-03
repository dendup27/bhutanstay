using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class Property : Business<Property>
{
    public static Property NewProperty() => new();

    public Guid OwnerId { get; set; }
    public Guid PropertyTypeId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public int StatusId { get; set; }
    public string Icon { get; set; }
    public int Rating { get; set; }
    public int ReviewCount { get; set; }
    public decimal CommissionRate { get; set; }
    public string EmailAddress { get; set; }
    public string PhoneNo { get; set; }
    public DateTime? CheckinDate { get; set; }
    public DateTime? CheckoutDate { get; set; }
    public string RejectionReason { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string AccountName { get; set; }
    public string AccountNo { get; set; }
}