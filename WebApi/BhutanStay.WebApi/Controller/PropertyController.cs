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
public class PropertyController(PropertyPersister propertyPersister, Token token, ILogger<PropertyController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="property"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] Property property)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyPersister.Save(Token.AccessToken, property);
                return Ok(property);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving property");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="property"></param>
    /// <returns></returns>
    [HttpPut]
    //[Authorize(Roles = "Admin,Owner")]
    public IActionResult Put([FromBody] Property property)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyPersister.Save(Token.AccessToken, property);
                return Ok(property);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating property");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="property"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] Property property)
    {
        try
        {
            if (ModelState.IsValid)
            {
                property.SoftDelete();
                propertyPersister.Save(Token.AccessToken, property);
                return Ok(property);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting property");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="property"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Approve([FromBody] Property property)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyPersister.Approve(Token.AccessToken, property);
                return Ok(property);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting property");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Property' object to the database.
    /// </summary>
    /// <param name="property"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Reject([FromBody] Property property)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyPersister.Reject(Token.AccessToken, property);
                return Ok(property);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting property");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Property.NewProperty());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var property = propertyPersister.GetById(id);
        return Ok(property);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var propertyList = propertyPersister.GetList();
        return Ok(propertyList);
    }

    #endregion
}