using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class BookingList : BusinessList<Booking>
{
    public static BookingList NewBookingList() => new();
}