using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading.Tasks;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Model.Trans.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Persister.TransPersister;
using BhutanStay.Security.Security;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Controller;
using BhutanStay.Utility.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BhutanStay.WebApi.Controller;

[ApiController]
[Route("api/[controller]/[action]")]
// [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UserController(
    UserPersister userPersister,
    UserTransPersister userTransPersister,
    UserRolePersister userRolePersister,
    Token token,
    ILogger<UserController> logger,
    IConfiguration configuration,
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    ITokenManager tokenManager) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'User' object to the database.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [HttpPost, SkipTransactionFilter]
    public async Task<IActionResult> Post([FromBody] User user)
    {
        if (ModelState.IsValid)
        {
            var password = configuration.GetValue<string>("AppSettings:DefaultPassword") ?? string.Empty;

            var identityUser = new IdentityUser
            {
                UserName = user.Name,
                Email = user.Email
            };

            var result = await userManager.CreateAsync(identityUser, password);

            if (result.Succeeded)
            {
                identityUser = await userManager.FindByNameAsync(userName: user.Name);

                if (identityUser == null)
                {
                    user.ErrorList.Add(new Error(ErrorType.SystemError, "Error while creating user!"));
                    return BadRequest(user.ErrorList);
                }

                user.AspNetUserId = Guid.Parse(identityUser.Id);
                userPersister.Save(Token.AccessToken, user);

                var userRole = new UserRole
                {
                    UserId = user.Id,
                    RoleId = user.RoleId,
                    IsActive = true,
                    LastChanged = DateTime.Now,
                    TransactedBy = user.TransactedBy,
                    Version = user.Version,
                    LogInfo = user.LogInfo
                };

                userRolePersister.Save(Token.AccessToken, userRole);
            }

            if (!result.Succeeded)
                user.ErrorList.Add(new Error(ErrorType.SystemError, "Username already exists!"));
        }

        return Ok(user);
    }

    /// <summary>
    /// Inserts the contents of a 'UserTrans' object to the database.
    /// </summary>
    /// <param name="userTrans"></param>
    /// <returns></returns>
    [HttpPost, SkipTransactionFilter]
    public async Task<IActionResult> PostTrans([FromBody] UserTrans userTrans)
    {
        if (ModelState.IsValid)
        {
            var password = configuration.GetValue<string>("AppSettings:DefaultPassword") ?? string.Empty;

            var identityUser = new IdentityUser
            {
                UserName = userTrans.User.Name,
                Email = userTrans.User.Email
            };

            var result = await userManager.CreateAsync(identityUser, password);

            if (result.Succeeded)
            {
                identityUser = await userManager.FindByNameAsync(userName: userTrans.User.Name);

                if (identityUser == null)
                {
                    userTrans.ErrorList.Add(new Error(ErrorType.SystemError, "Error while creating user!"));
                    return BadRequest(userTrans.User.ErrorList);
                }
                
                userTrans.User.AspNetUserId = Guid.Parse(identityUser.Id);
                
                userTransPersister.Save(Token.AccessToken, userTrans);
            }

            if (!result.Succeeded)
                userTrans.ErrorList.Add(new Error(ErrorType.SystemError, "Username already exists!"));
        }

        return Ok(userTrans);
    }
    
    /// <summary>
    /// Updates the contents of a 'User' object to the database.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [HttpPut]
    public async Task<IActionResult> Put([FromBody] User user)
    {
        if (ModelState.IsValid)
        {
            var identityUser = await userManager.FindByNameAsync(userName: user.Name);

            if (identityUser == null)
            {
                user.ErrorList.Add(new Error(ErrorType.SystemError, "User not found!"));
                return BadRequest(user.ErrorList);
            }

            userPersister.Save(Token.AccessToken, user);

            var userRole = userRolePersister.GetByUserId(user.Id);

            userRole.RoleId = user.RoleId;
            userRole.LastChanged = DateTime.Now;
            userRole.TransactedBy = user.TransactedBy;
            userRole.LogInfo = user.LogInfo;

            userRolePersister.Save(Token.AccessToken, userRole);
            return Ok(user);
        }

        user.ErrorList.Add(new Error(ErrorType.ValidationError, "Validation Error"));
        return Ok(user);
    }

    /// <summary>
    /// Deletes the contents of a 'User' object to the database.
    /// </summary>
    /// <param name="user"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] User user)
    {
        try
        {
            if (ModelState.IsValid)
            {
                user.SoftDelete();
                userPersister.Save(Token.AccessToken, user);
                return Ok(user);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting user");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// To change the password
    /// </summary>
    /// <param name="changePassword"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePassword changePassword)
    {
        if (ModelState.IsValid)
        {
            await userTransPersister.ChangePassword(Token.AccessToken, changePassword);
            return Ok(changePassword);
        }
        
        return BadRequest(ModelState);
    }
    
    #endregion

    #region Access Token

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> GetAccessToken([FromBody] UserLogin userLogin)
    {
        try
        {
            var result = await signInManager.PasswordSignInAsync(userLogin.Username, userLogin.Password, false, false);

            if (result.Succeeded)
            {
                var user = userPersister.GetUserByUsername(Token.AccessToken, userLogin.Username);

                if (user == null || user.IsBlocked)
                    return BadRequest();

                var status = Convert.ToBoolean(configuration["SecurityInfo:IsRefreshTokenEnabled"] ?? "false");

                if (status)
                {
                    var token = await tokenManager.GetAccessTokenWithRefreshToken(Token.AccessToken, user);
                    return Ok(token);
                }

                var tokens = tokenManager.GenerateAccessToken(userLogin.Username, user.Id);
                return Ok(tokens);
            }

            return BadRequest();
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

    [HttpPost, AllowAnonymous]
    public async Task<IActionResult> GetRefreshToken(TokenModel tokenModel)
    {
        try
        {
            var user = userPersister.GetUserByUsername(Token.AccessToken, tokenModel.Username);

            if (user == null || user.IsBlocked)
            {
                return BadRequest();
            }

            var refreshToken = await tokenManager.CreateRefreshToken(Token.AccessToken, tokenModel, user);
            return Ok(refreshToken);
        }
        catch (Exception)
        {
            return BadRequest();
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(BhutanStay.Model.Basic.Model.User.NewUser());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var user = userPersister.GetById(Token.AccessToken, id);
        return Ok(user);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var userList = userPersister.GetList(Token.AccessToken);
        return Ok(userList);
    }

    #endregion
}