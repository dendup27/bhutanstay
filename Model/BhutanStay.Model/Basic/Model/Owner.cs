using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class Owner : Business<Owner>
{
    public static Owner NewOwner() => new();

    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string Address { get; set; }
    public string AvatarUrl { get; set; }
    public int StatusId { get; set; }
    public string DocumentUrl { get; set; }
    public string RejectionReason { get; set; }
    public DateTime VerificationDate { get; set; }
}