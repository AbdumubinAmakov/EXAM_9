using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.CategoryDtos;

public class CategoryCreateDto
{
    [Required(ErrorMessage = "Ном ҳатмист")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }
}

