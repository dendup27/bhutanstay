using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.List;

[Serializable]
public class TokenDataList : BusinessList<TokenData>
{
    public static TokenDataList NewTokenDataList() => new();
}