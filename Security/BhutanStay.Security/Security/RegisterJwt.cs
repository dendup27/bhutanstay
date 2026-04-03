using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace BhutanStay.Security.Security;

public static class RegisterJwt
{
    public static void ConfigureJwtService(this IServiceCollection services, Action<JwtBearerOptions> jwtOptions = null)
    {
        JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

        services.AddScoped<ITokenManager, JwtTokenManager>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer("Bearer", config =>
            {
                config.SaveToken = true;
                config.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateAudience = true,
                    ValidateIssuer = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecurityInfo.SecretKey)),
                    ValidIssuer = SecurityInfo.Issuer,
                    ValidAudience = SecurityInfo.Audience,
                };

                jwtOptions?.Invoke(config);
            });
    }

    public static void ConfigureJwt(this IApplicationBuilder self)
    {
        self.UseAuthentication();
    }
}