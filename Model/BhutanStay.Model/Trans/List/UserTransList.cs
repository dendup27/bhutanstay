using BhutanStay.Model.Trans.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Trans.List;

[Serializable]
public class UserTransList : BusinessList<UserTrans>
{
    public static UserTransList NewUserTransList() => new();
}