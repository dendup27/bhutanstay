using BhutanStay.IDal.Dal;
using BhutanStay.IDal.Dto;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Utility.Helpers;

namespace BhutanStay.Persister.Persister;

[Serializable]
public class RefreshTokenPersister(IRefreshTokenDal refreshTokenDal)
{
    private readonly IRefreshTokenDal _refreshTokenDal = refreshTokenDal;

    #region CURD

    public async Task UpdateRefreshToken(string accessToken, TokenData refreshToken)
    {
        var refreshTokenDto = new RefreshTokenDto
        {
            Id = refreshToken.Id,
            UserId = refreshToken.UserId,
            RefreshToken = refreshToken.RefreshToken,
            RefreshTokenExpiryDate = refreshToken.RefreshTokenExpiryDate,
            AccessTokenExpiryDate = refreshToken.AccessTokenExpiryDate,
            IsActive = true,
            TransactedBy = refreshToken.TransactedBy,
            TransactedDate = DateTimeHelper.CurrentDateTime,
            Version = refreshToken.Version,
            LastChanged = refreshToken.LastChanged,
            LogInfo = refreshToken.LogInfo,
        };

        await _refreshTokenDal.UpdateRefreshTokenAsync(refreshTokenDto);
        refreshToken.LastChanged = refreshTokenDto.LastChanged;
    }

    #endregion

    public TokenData GetTokenDataUser(string accessToken, Guid userId)
    {
        var data = _refreshTokenDal.FetchByUserId(userId);

        var tokendata = new TokenData
        {
            Id = data.Id,
            UserId = data.UserId,
            RefreshToken = data.RefreshToken,
            RefreshTokenExpiryDate = data.RefreshTokenExpiryDate,
            AccessTokenExpiryDate = data.AccessTokenExpiryDate,
            IsActive = data.IsActive,
            TransactedBy = data.TransactedBy,
            TransactedDate = data.TransactedDate,
            Remark = data.Remark,
            LastChanged = data.LastChanged,
            Version = data.Version
        };

        return tokendata;
    }
}