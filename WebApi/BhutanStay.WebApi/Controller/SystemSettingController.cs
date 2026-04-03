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
public class SystemSettingController(SystemSettingPersister systemSettingPersister, Token token, ILogger<SystemSettingController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="systemSetting"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] SystemSetting systemSetting)
    {
        try
        {
            if (ModelState.IsValid)
            {
                systemSettingPersister.Save(Token.AccessToken, systemSetting);
                return Ok(systemSetting);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving system setting");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="systemSetting"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] SystemSetting systemSetting)
    {
        try
        {
            if (ModelState.IsValid)
            {
                systemSettingPersister.Save(Token.AccessToken, systemSetting);
                return Ok(systemSetting);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating system setting");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'SystemSetting' object to the database.
    /// </summary>
    /// <param name="systemSetting"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] SystemSetting systemSetting)
    {
        try
        {
            if (ModelState.IsValid)
            {
                systemSetting.SoftDelete();
                systemSettingPersister.Save(Token.AccessToken, systemSetting);
                return Ok(systemSetting);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting system setting");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(SystemSetting.NewSystemSetting());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var systemSetting = systemSettingPersister.GetById(id);
        return Ok(systemSetting);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var systemSettingList = systemSettingPersister.GetList();
        return Ok(systemSettingList);
    }

    #endregion
}