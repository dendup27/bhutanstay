using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class SystemSettingDto : BaseDto
{
    public string Key { get; set; }
    public string Value { get; set; }
    public int TypeId { get; set; }
    public int CategoryId { get; set; }
}