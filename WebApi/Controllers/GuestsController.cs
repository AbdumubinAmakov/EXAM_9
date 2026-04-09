using System;
using Application.DTOs.GuestDtos;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController(IGuestService guestService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await guestService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await guestService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(GuestCreateDto dto)
    {
        var result = await guestService.CreateAsync(dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.Conflict ? Conflict(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GuestUpdateDto dto)
    {
        var result = await guestService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await guestService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : Conflict(result.ErrorMessage);
        return NoContent();
    }
    // GET /api/guests/top-visitors
[HttpGet("top-visitors")]
public async Task<IActionResult> GetTopVisitors()
{
    var result = await guestService.GetTopVisitorsAsync();
    return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
}
}