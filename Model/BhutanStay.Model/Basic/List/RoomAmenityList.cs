using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class RoomAmenityList : BusinessList<RoomAmenity>
{
    public static RoomAmenityList NewRoomAmenityList() => new();
}