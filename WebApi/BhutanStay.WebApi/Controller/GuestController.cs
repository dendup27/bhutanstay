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
public class GuestController(GuestPersister guestPersister, Token token, ILogger<GuestController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="guest"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] Guest guest)
    {
        try
        {
            if (ModelState.IsValid)
            {
                guestPersister.Save(Token.AccessToken, guest);
                return Ok(guest);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving guest");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="guest"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] Guest guest)
    {
        try
        {
            if (ModelState.IsValid)
            {
                guestPersister.Save(Token.AccessToken, guest);
                return Ok(guest);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating guest");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'Guest' object to the database.
    /// </summary>
    /// <param name="guest"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] Guest guest)
    {
        try
        {
            if (ModelState.IsValid)
            {
                guest.SoftDelete();
                guestPersister.Save(Token.AccessToken, guest);
                return Ok(guest);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting guest");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Guest.NewGuest());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var guest = guestPersister.GetById(id);
        return Ok(guest);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var guestList = guestPersister.GetList();
        return Ok(guestList);
    }

    #endregion
}