using BhutanStay.Utility.Base;

namespace BhutanStay.IDal.Dto;

[Serializable]
public class UserRoleDto : BaseDto
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
}