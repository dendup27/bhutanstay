using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class UserDto : BaseDto
{
    #region Public Fields

    public Guid AspNetUserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string AvatarUrl { get; set; }
    public DateTime LastLoginDate { get; set; }

    #endregion
}