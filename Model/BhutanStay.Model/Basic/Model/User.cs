using BhutanStay.Utility.Base;

namespace BhutanStay.Model.Basic.Model;

[Serializable]
public class User : Business<User>
{
    public static User NewUser() => new();

    public Guid AspNetUserId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string PhoneNo { get; set; }
    public string AvatarUrl { get; set; }
    public DateTime LastLoginDate { get; set; }
    public bool IsBlocked { get; set; }
    public int RoleId { get; set; }
}