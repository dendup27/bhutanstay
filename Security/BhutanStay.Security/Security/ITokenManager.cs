using BhutanStay.Model.Basic.Model;

namespace BhutanStay.Security.Security;

public interface ITokenManager
{
    TokenModel GenerateAccessToken(string userName, Guid userId);

    Task<TokenModel> CreateRefreshToken(string accessToken, TokenModel tokenModel, User user);

    Task<TokenModel> GetAccessTokenWithRefreshToken(string accessToken, User user);
}