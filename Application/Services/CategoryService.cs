using System;
using Application.Common;
using Application.DTOs.CategoryDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepo, ILogger<CategoryService> logger) : ICategoryService
{
    public async Task<Result<List<CategoryResponseDto>>> GetAllAsync()
    {
        try
        {
            var categories = await categoryRepo.GetAllAsync();
            var result = categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                RoomCount = c.Rooms.Count
            }).ToList();

            return Result<List<CategoryResponseDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани категорияҳо");
            return Result<List<CategoryResponseDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<CategoryResponseDto>> GetByIdAsync(int id)
    {
        try
        {
            var category = await categoryRepo.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryResponseDto>.NotFound($"Категория бо Id={id} ёфт нашуд");

            var dto = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                RoomCount = category.Rooms.Count
            };

            return Result<CategoryResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани категория Id={Id}", id);
            return Result<CategoryResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<CategoryResponseDto>> CreateAsync(CategoryCreateDto dto)
    {
        try
        {
            var exists = await categoryRepo.NameExistsAsync(dto.Name);
            if (exists)
                return Result<CategoryResponseDto>.Conflict($"Категорияи '{dto.Name}' аллакай мавҷуд аст");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await categoryRepo.AddAsync(category);
            await categoryRepo.SaveChangesAsync();

            var response = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                RoomCount = 0
            };

            return Result<CategoryResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми сохтани категория");
            return Result<CategoryResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<CategoryResponseDto>> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        try
        {
            var category = await categoryRepo.GetByIdAsync(id);
            if (category == null)
                return Result<CategoryResponseDto>.NotFound($"Категория бо Id={id} ёфт нашуд");

            var exists = await categoryRepo.NameExistsAsync(dto.Name, id);
            if (exists)
                return Result<CategoryResponseDto>.Conflict($"Номи '{dto.Name}' аллакай мавҷуд аст");

            category.Name = dto.Name;
            category.Description = dto.Description;

            categoryRepo.Update(category);
            await categoryRepo.SaveChangesAsync();

            var response = new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                RoomCount = category.Rooms.Count
            };

            return Result<CategoryResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми навсозии категория Id={Id}", id);
            return Result<CategoryResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var category = await categoryRepo.GetByIdAsync(id);
            if (category == null)
                return Result<bool>.NotFound($"Категория бо Id={id} ёфт нашуд");

            var hasRooms = await categoryRepo.HasRoomsAsync(id);
            if (hasRooms)
                return Result<bool>.Conflict("Ин категория утоқҳо дорад ва нест карда намешавад");

            categoryRepo.Delete(category);
            await categoryRepo.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми нест кардани категория Id={Id}", id);
            return Result<bool>.Failure("Хатогии дохилӣ рух дод");
        }
    }
}
