using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace BhutanStay.Utility.Utilities;

public static class EnumUtility
{
    public static string GetDisplayName(Enum enumValue)
    {
        var memberInfoList = enumValue.GetType().GetMember(enumValue.ToString());

        if (memberInfoList.Length != 0)
        {
            return memberInfoList.First().GetCustomAttribute<DisplayAttribute>() != null ? memberInfoList.First().GetCustomAttribute<DisplayAttribute>()?.GetName() : enumValue.ToString();
        }

        return enumValue.ToString();
    }

    public static string GetDisplayShortName(Enum enumValue)
    {
        var memberInfoList = enumValue.GetType().GetMember(enumValue.ToString());

        if (memberInfoList.Length != 0)
        {
            return memberInfoList.First().GetCustomAttribute<DisplayAttribute>() != null ? memberInfoList.First().GetCustomAttribute<DisplayAttribute>()?.GetShortName() : enumValue.ToString();
        }

        return enumValue.ToString();
    }
}