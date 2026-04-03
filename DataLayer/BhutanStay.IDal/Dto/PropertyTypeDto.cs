using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class PropertyTypeDto : BaseDto
{
    #region Public Fields
    
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }

    #endregion
}