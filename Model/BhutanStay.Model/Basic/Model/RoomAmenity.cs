using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class RoomAmenity : Business<RoomAmenity>
{
    public static RoomAmenity NewRoomAmenity() => new();

    public Guid RoomId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
}