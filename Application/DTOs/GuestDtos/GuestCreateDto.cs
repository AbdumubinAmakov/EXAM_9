using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.GuestDtos;

public class GuestCreateDto
{
    [Required(ErrorMessage = "Номи пурра ҳатмист")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон ҳатмист")]
    [MaxLength(20)]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Nationality { get; set; }
}
