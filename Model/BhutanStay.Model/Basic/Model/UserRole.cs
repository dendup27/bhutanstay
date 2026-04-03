using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class UserRole : Business<UserRole>
{
    public static UserRole NewUserRole() => new();

    public Guid UserId { get; set; }
    public int RoleId { get; set; }
}