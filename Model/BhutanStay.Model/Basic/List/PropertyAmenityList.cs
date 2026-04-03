using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class PropertyAmenityList : BusinessList<PropertyAmenity>
{
    public static PropertyAmenityList NewPropertyAmenityList() => new();

    public Guid PropertyId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
}