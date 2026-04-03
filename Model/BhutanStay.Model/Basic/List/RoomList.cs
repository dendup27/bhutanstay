using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class RoomList : BusinessList<Room>
{
    public static RoomList NewRoomList() => new();
}