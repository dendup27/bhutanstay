using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Utility.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BhutanStay.Security.Security;

public class JwtTokenManager(IConfiguration configuration, RefreshTokenPersister refreshTokenPersister, UserRolePersister userRolePersister) : ITokenManager
{
    public TokenModel GenerateAccessToken(string userName, Guid userId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.NameId, userName),
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
        };

        var userRoleList = userRolePersister.GetListByUserId(userId);

        // Add all roles to claims
        foreach (var role in userRoleList)
        {
            claims.Add(new Claim(ClaimTypes.Role, ((UserRoleEnum)role.RoleId).ToString()));
        }

        var token = new TokenBuilder()
            .AddAudience(SecurityInfo.Audience)
            .AddIssuer(SecurityInfo.Issuer)
            .AddExpiry(SecurityInfo.ExpiryInMinutes)
            .AddKey(SecurityInfo.SecretKey, SecurityInfo.Algorithm)
            .AddClaims(claims)
            .Build();

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenModel
        {
            AccessToken = accessToken,
            ExpiresIn = SecurityInfo.ExpiryInMinutes,
        };
    }

    public async Task<TokenModel> GetAccessTokenWithRefreshToken(string accessToken, User user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.NameId, user.Name),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString())
        };
        
        var userRoleList = userRolePersister.GetListByUserId(user.Id);

        // Add all roles to claims
        foreach (var role in userRoleList)
        {
            claims.Add(new Claim(ClaimTypes.Role, ((UserRoleEnum)role.RoleId).ToString()));
        }

        var token = CreateAccessToken(claims);
        var refreshToken = GenerateRefreshToken();

        var refreshTokenValidityInDays = Convert.ToInt32(configuration["SecurityInfo:RefreshTokenValidityInDays"] ?? "7");
        var status = Convert.ToBoolean(configuration["SecurityInfo:IsRefreshTokenEnabled"] ?? "false");

        if (status)
        {
            TokenData tokendata = new()
            {
                UserId = user.Id,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiryDate = token.ValidTo,
                RefreshTokenExpiryDate = DateTime.UtcNow.AddDays(refreshTokenValidityInDays),
                TransactedBy = user.TransactedBy,
                Version = user.Version,
                LogInfo = user.LogInfo
            };

            await refreshTokenPersister.UpdateRefreshToken(accessToken, tokendata);
        }

        TokenModel tkn = new()
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            RefreshToken = refreshToken,
            ExpiryDate = token.ValidTo
        };
        return tkn;
    }

    public async Task<TokenModel> CreateRefreshToken(string accessToken, TokenModel tokenModel, User user)
    {
        if (tokenModel is null)
            throw new Exception("Invalid client request");

        var refreshToken = tokenModel.RefreshToken;

        var tokenDataUser = refreshTokenPersister.GetTokenDataUser(accessToken, user.Id);

        if (tokenDataUser == null)
            throw new Exception("Invalid user");

        if (tokenDataUser.RefreshToken != refreshToken && tokenDataUser.UserId != user.Id)
            throw new Exception("Invalid refresh token");

        if (tokenDataUser.RefreshTokenExpiryDate <= DateTime.UtcNow)
            throw new Exception("Invalid refresh token time");

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.NameId, tokenModel.Username),
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        };

        var userRoleList = userRolePersister.GetListByUserId(user.Id);
        
        // Add all roles to claims
        foreach (var role in userRoleList)
        {
            claims.Add(new Claim(ClaimTypes.Role, ((UserRoleEnum)role.RoleId).ToString()));
        }

        var newAccessToken = CreateAccessToken(claims);
        var newRefreshToken = GenerateRefreshToken();

        var refreshTokenValidityInDays = Convert.ToInt32(configuration["SecurityInfo:RefreshTokenValidityInDays"] ?? "7");
        var status = Convert.ToBoolean(configuration["SecurityInfo:RefreshTokenEnabled"] ?? "false");

        if (status)
        {
            TokenData tokendata = new()
            {
                UserId = user.Id,
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                AccessTokenExpiryDate = newAccessToken.ValidTo,
                RefreshTokenExpiryDate = DateTime.UtcNow.AddDays(refreshTokenValidityInDays),
                TransactedBy = tokenModel.Username,
                LogInfo = user.LogInfo
            };

            await refreshTokenPersister.UpdateRefreshToken(accessToken, tokendata);
        }

        TokenModel newTokenModel = new()
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
            RefreshToken = newRefreshToken,
            ExpiryDate = newAccessToken.ValidTo
        };
        return newTokenModel;
    }

    private JwtSecurityToken CreateAccessToken(List<Claim> authClaims)
    {
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["SecurityInfo:Secretkey"] ?? string.Empty));
        var tokenValidityInMinutes = Convert.ToInt32(configuration["SecurityInfo:TokenValidityInMinutes"] ?? "480");

        var token = new JwtSecurityToken(
            issuer: configuration["SecurityInfo:Issuer"],
            audience: configuration["SecurityInfo:Audience"],
            expires: DateTime.UtcNow.AddMinutes(tokenValidityInMinutes),
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return token;
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[64];

        using var rng = RandomNumberGenerator.Create();
        
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}