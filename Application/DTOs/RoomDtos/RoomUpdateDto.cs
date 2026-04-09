using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.RoomDtos;

public class RoomUpdateDto
{
    [Required]
    [MaxLength(10)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, 100000)]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 20)]
    public int Capacity { get; set; }

    [Required]
    public int CategoryId { get; set; }
}