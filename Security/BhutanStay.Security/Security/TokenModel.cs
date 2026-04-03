using BhutanStay.Utility.Base;

namespace BhutanStay.Security.Security;

public class TokenModel
{
    public string Username { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime? ExpiryDate { get; set; }
    public string Errors { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public Guid OwnerId { get; set; }
    public Guid UserId { get; set; }
    
    public ErrorList ErrorList { get; set; } = ErrorList.NewErrorList();
}