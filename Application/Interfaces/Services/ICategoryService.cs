using System;
using Application.Common;
using Application.DTOs.CategoryDtos;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<Result<List<CategoryResponseDto>>> GetAllAsync();
    Task<Result<CategoryResponseDto>> GetByIdAsync(int id);
    Task<Result<CategoryResponseDto>> CreateAsync(CategoryCreateDto dto);
    Task<Result<CategoryResponseDto>> UpdateAsync(int id, CategoryUpdateDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}
