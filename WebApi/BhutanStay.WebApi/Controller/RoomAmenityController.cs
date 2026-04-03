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
public class RoomAmenityController(RoomAmenityPersister roomAmenityPersister, Token token, ILogger<RoomAmenityController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="roomAmenity"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] RoomAmenity roomAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomAmenityPersister.Save(Token.AccessToken, roomAmenity);
                return Ok(roomAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving room amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="roomAmenity"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] RoomAmenity roomAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomAmenityPersister.Save(Token.AccessToken, roomAmenity);
                return Ok(roomAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating room amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'PropertyAmenity' object to the database.
    /// </summary>
    /// <param name="roomAmenity"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] RoomAmenity roomAmenity)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomAmenity.SoftDelete();
                roomAmenityPersister.Save(Token.AccessToken, roomAmenity);
                return Ok(roomAmenity);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting room amenity");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(RoomAmenity.NewRoomAmenity());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var roomAmenity = roomAmenityPersister.GetById(id);
        return Ok(roomAmenity);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var roomAmenityList = roomAmenityPersister.GetList();
        return Ok(roomAmenityList);
    }

    #endregion
}