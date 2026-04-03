using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class UserRoleList : BusinessList<UserRole>
{
    public static UserRoleList NewUserRoleList() => new();
}