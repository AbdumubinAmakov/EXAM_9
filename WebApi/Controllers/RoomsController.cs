using System;
using Application.DTOs.RoomDtos;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomService roomService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] RoomFilterRequest filter)
    {
        var result = await roomService.GetAllAsync(filter);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await roomService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RoomCreateDto dto)
    {
        var result = await roomService.CreateAsync(dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.Conflict ? Conflict(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RoomUpdateDto dto)
    {
        var result = await roomService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await roomService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : Conflict(result.ErrorMessage);
        return NoContent();
    }
    [HttpGet("statistics")]
    public async Task<IActionResult> Statistics()
    {
        var result = await roomService.GetStatisticsAsync();
        return Ok(result.Data);
    }

    [HttpGet("top-booked")]
public async Task<IActionResult> TopBooked()
{
    var result = await roomService.GetTopBookedAsync();
    return Ok(result.Data);
}
[HttpGet("details")]
public async Task<IActionResult> Details(int id)
{
    var result = await roomService.GetDetailsAsync(id);
    return Ok(result.Data);
}
// GET /api/rooms/top-booked
[HttpGet("top-booked5")]
public async Task<IActionResult> GetTopBooked()
{
    var result = await roomService.GetTop5BookedAsync();
    return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
}

// GET /api/rooms/details/{id}
[HttpGet("details/{id}")]
public async Task<IActionResult> GetDetails(int id)
{
    var result = await roomService.GetDetailByIdAsync(id);
    if (!result.IsSuccess)
        return result.ErrorType == ErrorType.NotFound
            ? NotFound(result.ErrorMessage)
            : BadRequest(result.ErrorMessage);

    return Ok(result.Data);
}
}