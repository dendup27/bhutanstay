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
public class PropertyTypeController(PropertyTypePersister propertyTypePersister, Token token, ILogger<PropertyTypeController> logger) : BaseController(token)
{
    #region CRUD Operations

    [HttpPost]
    public IActionResult Post([FromBody] PropertyType propertyType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyTypePersister.Save(Token.AccessToken, propertyType);
                return Ok(propertyType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving property type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPut]
    public IActionResult Put([FromBody] PropertyType propertyType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyTypePersister.Save(Token.AccessToken, propertyType);
                return Ok(propertyType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating property type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpDelete]
    public IActionResult Delete([FromBody] PropertyType propertyType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                propertyType.SoftDelete();
                propertyTypePersister.Save(Token.AccessToken, propertyType);
                return Ok(propertyType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting property type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(PropertyType.NewPropertyType());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var propertyType = propertyTypePersister.GetById(id);
        return Ok(propertyType);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var propertyTypeList = propertyTypePersister.GetList();
        return Ok(propertyTypeList);
    }

    #endregion
}