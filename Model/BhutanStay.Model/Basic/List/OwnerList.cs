using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class OwnerList : BusinessList<Owner>
{
    public static OwnerList NewOwnerList() => new();
}