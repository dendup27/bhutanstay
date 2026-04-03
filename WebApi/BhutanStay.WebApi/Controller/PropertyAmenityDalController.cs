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
public class PropertyAmenityController(PropertyAmenityPersister propertyAmenityPersister, Token token, ILogger<PropertyAmenityController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="propertyAmenity"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] PropertyAmenity propertyAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyAmenityPersister.Save(Token.AccessToken, propertyAmenity);
                return Ok(propertyAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving property amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="propertyAmenity"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] PropertyAmenity propertyAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyAmenityPersister.Save(Token.AccessToken, propertyAmenity);
                return Ok(propertyAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating property amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="propertyAmenity"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] PropertyAmenity propertyAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyAmenity.SoftDelete();
                propertyAmenityPersister.Save(Token.AccessToken, propertyAmenity);
                return Ok(propertyAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting property amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(PropertyAmenity.NewPropertyAmenity());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var propertyAmenity = propertyAmenityPersister.GetById(id);
        return Ok(propertyAmenity);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var propertyAmenityList = propertyAmenityPersister.GetList();
        return Ok(propertyAmenityList);
    }

    #endregion
}