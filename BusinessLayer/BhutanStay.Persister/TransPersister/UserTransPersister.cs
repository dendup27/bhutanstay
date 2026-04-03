using BhutanStay.Model.Basic.Model;
using BhutanStay.Model.Trans.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Utility.Base;
using Microsoft.AspNetCore.Identity;

namespace BhutanStay.Persister.TransPersister;

/// <summary>
/// Class that saves the contents of the 'UserTrans' object to the database.
/// </summary>
[Serializable]
public class UserTransPersister(UserPersister userPersister, UserRolePersister userRolePersister, UserManager<IdentityUser> userManager) : BusinessPersister<UserTrans>
{
    #region Data Persisting Methods

    /// <summary>
    /// Inserts contents of a 'UserTrans' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="userTrans">Instance of a 'UserTrans' object with properties containing values.</param>
    protected override void Insert(string accessToken, UserTrans userTrans)
    {
        userPersister.Save(accessToken, userTrans.User);
        if (userTrans.User.ErrorList.Count > 0)
        {
            userTrans.ErrorList.AddRange(userTrans.User.ErrorList);
            return;
        }

        foreach (var role in userTrans.UserRoleList)
        {
            var userRole = new UserRole
            {
                UserId = userTrans.User.Id,
                RoleId = role.RoleId,
                IsActive = true,
                LastChanged = DateTime.Now,
                TransactedBy = userTrans.TransactedBy,
                LogInfo = userTrans.LogInfo
            };

            userRolePersister.Save(accessToken, userRole);
            if (userRole.ErrorList.Count > 0)
            {
                userTrans.ErrorList.AddRange(userTrans.User.ErrorList);
                return;
            }
        }
    }

    /// <summary>
    /// Updates contents of a 'UserTrans' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="userTrans">Instance of a 'UserTrans' object with properties containing values.</param>
    protected override void Update(string accessToken, UserTrans userTrans)
    {
    }

    /// <summary>
    /// Deletes contents of a 'UserTrans' object to the database.
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="userTrans">Instance of a 'UserTrans' object with properties containing values.</param>
    protected override void Delete(string accessToken, UserTrans userTrans)
    {
    }
    
    /// <summary>
    /// To change the password
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="changePassword"></param>
    public async Task ChangePassword(string accessToken, ChangePassword changePassword)
    {
        var user = await userManager.FindByIdAsync(changePassword.UserId.ToString());

        if (user == null)
        {
            changePassword.ErrorList.Add(new Error(ErrorType.SystemError, "User not found!"));
            return;
        }

        var result = await userManager.ChangePasswordAsync(user, changePassword.OldPassword, changePassword.NewPassword);

        if (!result.Succeeded)
        {
            changePassword.ErrorList.Add(new Error(ErrorType.SystemError, "Error while changing the password. Please try again!"));
        }
    }

    /// <summary>
    /// To reset the password
    /// </summary>
    /// <param name="accessToken"></param>
    /// <param name="resetPassword"></param>
    public async Task ResetPassword(string accessToken, ResetPassword resetPassword)
    {
        var user = await userManager.FindByEmailAsync(resetPassword.Email);

        if (user == null)
        {
            resetPassword.ErrorList.Add(new Error(ErrorType.SystemError, "User not found!"));
            return;
        }

        var result = await userManager.ResetPasswordAsync(user, resetPassword.Code, resetPassword.Password);

        if (!result.Succeeded)
        {
            resetPassword.ErrorList.Add(new Error(ErrorType.SystemError, "Error while changing the password. Please try again!"));
        }
    }
    
    protected override string GenerateDocumentNumber(string accessToken, UserTrans businessObject) => string.Empty;

    #endregion
}