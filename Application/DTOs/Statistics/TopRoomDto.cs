using System;

namespace Application.DTOs.Statistics;

public class TopRoomDto
{
    public string RoomNumber { get; set; }=string.Empty;
    public int TotalBookings { get; set; }
}
