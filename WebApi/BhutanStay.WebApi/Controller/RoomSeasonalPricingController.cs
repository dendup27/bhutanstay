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
public class RoomSeasonalPricingController(RoomSeasonalPricingPersister roomSeasonalPricingPersister, Token token, ILogger<RoomSeasonalPricingController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="roomSeasonalPricing"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] RoomSeasonalPricing roomSeasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomSeasonalPricingPersister.Save(Token.AccessToken, roomSeasonalPricing);
                return Ok(roomSeasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving room seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="roomSeasonalPricing"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] RoomSeasonalPricing roomSeasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomSeasonalPricingPersister.Save(Token.AccessToken, roomSeasonalPricing);
                return Ok(roomSeasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating room seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'RoomSeasonalPricing' object to the database.
    /// </summary>
    /// <param name="roomSeasonalPricing"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] RoomSeasonalPricing roomSeasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                roomSeasonalPricing.SoftDelete();
                roomSeasonalPricingPersister.Save(Token.AccessToken, roomSeasonalPricing);
                return Ok(roomSeasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting room seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(RoomSeasonalPricing.NewRoomSeasonalPricing());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var roomSeasonalPricing = roomSeasonalPricingPersister.GetById(id);
        return Ok(roomSeasonalPricing);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var roomSeasonalPricingList = roomSeasonalPricingPersister.GetList();
        return Ok(roomSeasonalPricingList);
    }

    #endregion
}