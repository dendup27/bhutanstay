using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class ChangePassword : Business<ChangePassword>
{
    public static ChangePassword NewChangePassword() => new();

    public Guid UserId { get; set; }
    public string UserName { get; set; }
    
    [Required]
    [DataType(DataType.Password)]
    [DisplayName("Current password")]
    public string OldPassword { get; set; }

    [Required]
    [StringLength(100, ErrorMessage = "The {0} must be at least {2} characters long.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [DisplayName("New password")]
    public string NewPassword { get; set; }
    
    [DataType(DataType.Password)]
    [DisplayName("Confirm new password")]
    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    public string ConfirmPassword { get; set; }
}