using System;

namespace Application.DTOs.CategoryDtos;

public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int RoomCount { get; set; }
}
