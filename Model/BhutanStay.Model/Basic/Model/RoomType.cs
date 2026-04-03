using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class RoomType : Business<RoomType>
{
    public static RoomType NewRoomType() => new();

    public string Name { get; set; }
    public string Description { get; set; }
    public int BaseCapacity { get; set; }
    public string Icon { get; set; }
}