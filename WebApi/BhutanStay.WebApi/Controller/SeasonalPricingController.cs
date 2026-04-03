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
public class SeasonalPricingController(SeasonalPricingPersister seasonalPricingPersister, Token token, ILogger<SeasonalPricingController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="seasonalPricing"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] SeasonalPricing seasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                seasonalPricingPersister.Save(Token.AccessToken, seasonalPricing);
                return Ok(seasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="seasonalPricing"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] SeasonalPricing seasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                seasonalPricingPersister.Save(Token.AccessToken, seasonalPricing);
                return Ok(seasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'SeasonalPricing' object to the database.
    /// </summary>
    /// <param name="seasonalPricing"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] SeasonalPricing seasonalPricing)
    {
        try
        {
            if (ModelState.IsValid)
            {
                seasonalPricing.SoftDelete();
                seasonalPricingPersister.Save(Token.AccessToken, seasonalPricing);
                return Ok(seasonalPricing);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting seasonal pricing");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(SeasonalPricing.NewSeasonalPricing());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var seasonalPricing = seasonalPricingPersister.GetById(id);
        return Ok(seasonalPricing);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var seasonalPricingList = seasonalPricingPersister.GetList();
        return Ok(seasonalPricingList);
    }

    #endregion
}