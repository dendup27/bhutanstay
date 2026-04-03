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
public class RoomTypeController(RoomTypePersister roomTypePersister, Token token, ILogger<RoomTypeController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="roomType"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] RoomType roomType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomTypePersister.Save(Token.AccessToken, roomType);
                return Ok(roomType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving room type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="roomType"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] RoomType roomType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomTypePersister.Save(Token.AccessToken, roomType);
                return Ok(roomType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating room type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'RoomType' object to the database.
    /// </summary>
    /// <param name="roomType"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] RoomType roomType)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomType.SoftDelete();
                roomTypePersister.Save(Token.AccessToken, roomType);
                return Ok(roomType);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting room type");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(RoomType.NewRoomType());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var roomType = roomTypePersister.GetById(id);
        return Ok(roomType);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var roomTypeList = roomTypePersister.GetList();
        return Ok(roomTypeList);
    }

    #endregion
}