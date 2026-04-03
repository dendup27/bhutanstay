using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class PropertyType : Business<PropertyType>
{
    public static PropertyType NewPropertyType() => new();
    
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
}