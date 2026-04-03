using System;
using BhutanStay.Model.Basic.Model;
using BhutanStay.Persister.Persister;
using BhutanStay.Persister.TransPersister;
using BhutanStay.Utility.Base;
using BhutanStay.Utility.Controller;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BhutanStay.WebApi.Controller;

[ApiController]
[Route("api/[controller]/[action]")]
// [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class BookingController(BookingTransPersister bookingTransPersister, BookingPersister bookingPersister, Token token, ILogger<BookingController> logger) : BaseController(token)
{
    #region CRUD Operations

    /// <summary>
    /// Inserts the contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="booking"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Post([FromBody] Booking booking)
    {
        try
        {
            if (ModelState.IsValid)
            {
                bookingTransPersister.Save(Token.AccessToken, booking);
                return Ok(booking);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while saving booking");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Updates the contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="booking"></param>
    /// <returns></returns>
    [HttpPut]
    public IActionResult Put([FromBody] Booking booking)
    {
        try
        {
            if (ModelState.IsValid)
            {
                bookingTransPersister.Save(Token.AccessToken, booking);
                return Ok(booking);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while updating booking");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Deletes the contents of a 'Booking' object to the database.
    /// </summary>
    /// <param name="booking"></param>
    /// <returns></returns>
    [HttpDelete]
    public IActionResult Delete([FromBody] Booking booking)
    {
        try
        {
            if (ModelState.IsValid)
            {
                booking.SoftDelete();
                bookingPersister.Save(Token.AccessToken, booking);
                return Ok(booking);
            }

            return BadRequest(ModelState);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occured while deleting booking");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    /// <summary>
    /// Update booking status to approve.
    /// </summary>
    /// <param name="booking"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Approve([FromBody] Booking booking)
    {
        if (ModelState.IsValid)
        {
            bookingTransPersister.Approve(Token.AccessToken, booking);
            return Ok(booking);
        }

        return BadRequest(ModelState);
    }

    /// <summary>
    /// Update booking status to approve
    /// </summary>
    /// <param name="booking"></param>
    /// <returns></returns>
    [HttpPost]
    public IActionResult Checkin([FromBody] Booking booking)
    {
        if (ModelState.IsValid)
        {
            bookingPersister.Checkin(Token.AccessToken, booking);
            return Ok(booking);
        }

        return BadRequest(ModelState);
    }

    [HttpPost]
    public IActionResult Checkout([FromBody] Booking booking)
    {
        if (ModelState.IsValid)
        {
            bookingTransPersister.Checkout(Token.AccessToken, booking);
            return Ok(booking);
        }

        return BadRequest(ModelState);
    }

    [HttpPost]
    public IActionResult Reject([FromBody] Booking booking)
    {
        if (ModelState.IsValid)
        {
            bookingTransPersister.Reject(Token.AccessToken, booking);
            return Ok(booking);
        }

        return BadRequest(ModelState);
    }

    #endregion

    #region Object API Calls

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(Booking.NewBooking());
    }

    [HttpGet]
    [Route("{id}")]
    public IActionResult GetById(Guid id)
    {
        var booking = bookingPersister.GetById(id);
        return Ok(booking);
    }

    [HttpGet]
    public IActionResult GetList()
    {
        var bookingList = bookingPersister.GetList();
        return Ok(bookingList);
    }

    #endregion
}