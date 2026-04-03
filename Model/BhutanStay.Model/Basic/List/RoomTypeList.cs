using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class RoomTypeList : BusinessList<RoomType>
{
    public static RoomTypeList NewRoomTypeList() => new();
}