using System;
using Application.DTOs.BookingDtos;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController(IBookingService bookingService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await bookingService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await bookingService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookingCreateDto dto)
    {
        var result = await bookingService.CreateAsync(dto);
        if (!result.IsSuccess)
        {
            if (result.ErrorType == ErrorType.NotFound) return NotFound(result.ErrorMessage);
            if (result.ErrorType == ErrorType.Conflict) return Conflict(result.ErrorMessage);
            return BadRequest(result.ErrorMessage);
        }
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    // POST /api/bookings/{id}/checkout
    [HttpPost("{id}/checkout")]
    public async Task<IActionResult> CheckOut(int id)
    {
        var result = await bookingService.CheckOutAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : Conflict(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await bookingService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : Conflict(result.ErrorMessage);
        return NoContent();
    }

    [HttpGet("active")]
    public async Task<IActionResult> Active()
    {
        var result = await bookingService.GetActiveAsync();
        return Ok(result.Data);
    }
    [HttpGet("history")]
    public async Task<IActionResult> GetGuestHistory([FromQuery] int guestId)
    {
        if (guestId <= 0)
            return BadRequest("guestId дуруст нест");

        var result = await bookingService.GetGuestHistoryAsync(guestId);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound
                ? NotFound(result.ErrorMessage)
                : BadRequest(result.ErrorMessage);

        return Ok(result.Data);
    }
}
