using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class PropertyAmenityDto : BaseDto
{
    public Guid PropertyId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
}