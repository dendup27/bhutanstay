using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class Guest : Business<Guest>
{
    public static Guest NewGuest() => new();

    public string FirstName { get; set; }
    public string MiddleName { get; set; }
    public string LastName { get; set; }
    public int GenderId { get; set; }
    public DateTime BirthDate { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string Nationality { get; set; }
    public int IdType { get; set; }
    public string IdNumber { get; set; }
    public string Address { get; set; }
    public string Note { get; set; }
    public int TotalBooking { get; set; }
    public decimal TotalSpent { get; set; }
}