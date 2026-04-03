using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BhutanStay.Security.Security;

public static class SecurityInfo
{
    public static string SecretKey { get; private set; } = string.Empty;
    public static string Issuer { get; private set; } = string.Empty;
    public static string Audience { get; private set; } = string.Empty;
    public static int ExpiryInMinutes { get; private set; }
    public static string Algorithm { get; private set; } = string.Empty;
    private static SymmetricSecurityKey SigningKey { get; set; }
    public static SigningCredentials SigningCredentials { get; set; }

    public static void ConfigureSecurityInfo(IConfiguration configuration)
    {
        var securityConfiguration = configuration.GetSection("SecurityInfo");

        SecretKey = securityConfiguration["SecretKey"] ?? string.Empty;
        Issuer = securityConfiguration["Issuer"] ?? string.Empty;
        Audience = securityConfiguration["Audience"] ?? string.Empty;
        Algorithm = securityConfiguration["Algorithm"] ?? string.Empty;

        ExpiryInMinutes = Convert.ToInt32(securityConfiguration["ExpiryInMinutes"] ?? "1");
        SigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(SecretKey));
        SigningCredentials = new SigningCredentials(SigningKey, Algorithm);
    }
}