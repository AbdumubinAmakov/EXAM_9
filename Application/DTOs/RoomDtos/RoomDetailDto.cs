using System;

namespace Application.DTOs.RoomDtos;

public class RoomDetailDto
{
public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<BookingInRoomDto> Bookings { get; set; } = new();
}
