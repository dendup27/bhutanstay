using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class SystemSetting : Business<SystemSetting>
{
    public static SystemSetting NewSystemSetting() => new();

    public string Key { get; set; }
    public string Value { get; set; }
    public int TypeId { get; set; }
    public int CategoryId { get; set; }
}