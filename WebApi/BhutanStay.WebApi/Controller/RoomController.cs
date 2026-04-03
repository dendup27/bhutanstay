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
public class RoomController(RoomPersister roomPersister, Token token, ILogger<RoomController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="room"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] Room room)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomPersister.Save(Token.AccessToken, room);
                return Ok(room);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving room");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="room"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] Room room)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomPersister.Save(Token.AccessToken, room);
                return Ok(room);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating room");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'Room' object to the database.
    /// </summary>
    /// <param name="room"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] Room room)
    {
        try
        {
            if (ModelState.IsValid)
            {
                room.SoftDelete();
                roomPersister.Save(Token.AccessToken, room);
                return Ok(room);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting room");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Room.NewRoom());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var room = roomPersister.GetById(id);
        return Ok(room);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var roomList = roomPersister.GetList();
        return Ok(roomList);
    }

    [HttpGet]
    public IActionResult GetAvailableRoomList()
    {
        var roomList = roomPersister.GetAvailableRoomList();
        return Ok(roomList);
    }

    #endregion

    #region Search

    /// <summary>
    /// Search room based on the provided filters
    /// </summary>
    /// <param name="cityName"></param>
    /// <param name="countryName"></param>
    /// <param name="checkinDate"></param>
    /// <param name="checkoutDate"></param>
    /// <param name="roomCapacity"></param>
    /// <returns></returns>
    [HttpGet]
    public IActionResult SearchRoomListByFilters(string cityName, string countryName, DateTime? checkinDate, DateTime? checkoutDate, int roomCapacity)
    {
        var roomList = roomPersister.SearchRoomListByFilters(cityName, countryName, checkinDate, checkoutDate, roomCapacity);
        return Ok(roomList);
    }

    #endregion
}