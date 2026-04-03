using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class RoomDto : BaseDto
{
    public Guid PropertyId { get; set; }
    public Guid RoomTypeId { get; set; }
    public string RoomNo { get; set; }
    public string Floor { get; set; }
    public int Capacity { get; set; }
    public decimal BasePrise { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
    public int StatusId { get; set; }
}