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
public class OwnerController(OwnerPersister ownerPersister, Token token, ILogger<OwnerController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of an 'Owner' object to the database.
    /// </summary>
    /// <param name="owner"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] Owner owner)
    {
        try
        {
            if (ModelState.IsValid)
            {
                ownerPersister.Save(Token.AccessToken, owner);
                return Ok(owner);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving owner");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of an 'Owner' object to the database.
    /// </summary>
    /// <param name="owner"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] Owner owner)
    {
        try
        {
            if (ModelState.IsValid)
            {
                ownerPersister.Save(Token.AccessToken, owner);
                return Ok(owner);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating owner");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of an 'Owner' object to the database.
    /// </summary>
    /// <param name="owner"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] Owner owner)
    {
        try
        {
            if (ModelState.IsValid)
            {
                owner.SoftDelete();
                ownerPersister.Save(Token.AccessToken, owner);
                return Ok(owner);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting owner");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls
    
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Owner.NewOwner());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var owner = ownerPersister.GetById(id);
        return Ok(owner);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var ownerList = ownerPersister.GetList();
        return Ok(ownerList);
    }

    #endregion
}