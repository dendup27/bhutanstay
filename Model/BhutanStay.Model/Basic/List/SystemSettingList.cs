using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class SystemSettingList : BusinessList<SystemSetting>
{
    public static SystemSettingList NewSystemSettingList() => new();
}