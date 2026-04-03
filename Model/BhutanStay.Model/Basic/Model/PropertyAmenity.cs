using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class PropertyAmenity : Business<PropertyAmenity>
{
    public static PropertyAmenity NewPropertyAmenity() => new();

    public Guid PropertyId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
}