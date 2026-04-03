using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class GuestList : BusinessList<Guest>
{
    public static GuestList NewGuestList() => new();
}