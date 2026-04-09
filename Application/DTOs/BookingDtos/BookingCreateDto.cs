using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.BookingDtos;
public class BookingCreateDto
{
    [Required]
    public int RoomId { get; set; }

    [Required]
    public int GuestId { get; set; }

    [Required]
    public DateTime CheckIn { get; set; }

    public DateTime? CheckOut { get; set; }
}
