using System;

namespace Application.DTOs.Statistics;

public class RoomStatisticsDto
{
    public int TotalRooms { get; set; }
    public decimal AveragePrice { get; set; }
    public int TotalBookings { get; set; }
}
