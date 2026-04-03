using BhutanStay.Model.Basic.List;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Trans.Model;

[Serializable]
public class UserTrans : Business<UserTrans>
{
    public static UserTrans NewUserTrans() => new();
    
    public User User { get; set; } = User.NewUser();
    public UserRole UserRole { get; set; } = UserRole.NewUserRole();
    public UserRoleList UserRoleList { get; set; } = UserRoleList.NewUserRoleList();
}