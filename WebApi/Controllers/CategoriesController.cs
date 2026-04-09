using System;
using Application.DTOs.CategoryDtos;
using Application.Interfaces.Services;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await categoryService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await categoryService.GetByIdAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CategoryCreateDto dto)
    {
        var result = await categoryService.CreateAsync(dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.Conflict ? Conflict(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CategoryUpdateDto dto)
    {
        var result = await categoryService.UpdateAsync(id, dto);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : BadRequest(result.ErrorMessage);
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await categoryService.DeleteAsync(id);
        if (!result.IsSuccess)
            return result.ErrorType == ErrorType.NotFound ? NotFound(result.ErrorMessage) : Conflict(result.ErrorMessage);
        return NoContent();
    }
}
