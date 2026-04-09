using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.RoomDtos;

public class RoomCreateDto
{
    [Required(ErrorMessage = "Рақами утоқ ҳатмист")]
    [MaxLength(10, ErrorMessage = "Рақам аз 10 аломат зиёд шуда наметавонад")]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [Range(1, 100000, ErrorMessage = "Нарх бояд мусбат бошад")]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 20, ErrorMessage = "Сиғоиш байни 1 ва 20 бошад")]
    public int Capacity { get; set; }

    [Required]
    public int CategoryId { get; set; }
}