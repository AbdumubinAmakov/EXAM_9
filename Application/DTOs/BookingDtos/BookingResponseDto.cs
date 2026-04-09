using System;

namespace Application.DTOs.BookingDtos;


public class BookingResponseDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string GuestFullName { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public bool IsActive => CheckOut == null;
}
