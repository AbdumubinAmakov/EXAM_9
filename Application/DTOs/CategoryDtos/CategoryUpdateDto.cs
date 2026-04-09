using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CategoryDtos;

public class CategoryUpdateDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}
