using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class PropertyList : BusinessList<Property>
{
    public static PropertyList NewPropertyList() => new();
}