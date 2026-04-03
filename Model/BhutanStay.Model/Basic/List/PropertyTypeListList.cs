using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class PropertyTypeList : BusinessList<PropertyType>
{
    public static PropertyTypeList NewPropertyTypeList() => new();
}