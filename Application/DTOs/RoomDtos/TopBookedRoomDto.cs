using System;

namespace Application.DTOs.RoomDtos;

public class TopBookedRoomDto
{
    public string RoomNumber { get; set; } = string.Empty;
    public int TotalBookings { get; set; }
}
