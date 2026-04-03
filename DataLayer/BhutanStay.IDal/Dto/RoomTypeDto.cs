using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class RoomTypeDto : BaseDto
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int BaseCapacity { get; set; }
    public string Icon { get; set; }
}