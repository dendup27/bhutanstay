using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class UserList : BusinessList<User>
{
    public static UserList NewUserList() => new();
}