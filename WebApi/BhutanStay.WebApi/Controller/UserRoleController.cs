using System;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BhutanStay.WebApi.Controller;

[ApiController]
[Route("api/[controller]/[action]")]
// [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class UserRoleController(UserRolePersister userRolePersister, Token token, ILogger<UserRoleController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="userRole"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] UserRole userRole)
    {
        try
        {
            if (ModelState.IsValid)
            {
                userRolePersister.Save(Token.AccessToken, userRole);
                return Ok(userRole);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving user role");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="userRole"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] UserRole userRole)
    {
        try
        {
            if (ModelState.IsValid)
            {
                userRolePersister.Save(Token.AccessToken, userRole);
                return Ok(userRole);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating user role");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'UserRole' object to the database.
    /// </summary>
    /// <param name="userRole"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] UserRole userRole)
    {
        try
        {
            if (ModelState.IsValid)
            {
                userRole.SoftDelete();
                userRolePersister.Save(Token.AccessToken, userRole);
                return Ok(userRole);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting user role");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(UserRole.NewUserRole());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var userRole = userRolePersister.GetById(id);
        return Ok(userRole);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var userRoleList = userRolePersister.GetList();
        return Ok(userRoleList);
    }

    #endregion
}