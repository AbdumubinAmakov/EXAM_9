using System;

namespace Application.DTOs.Reports;

public class DashboardStatisticsDto
{

    public int TotalRooms { get; set; }
    public int TotalGuests { get; set; }
    public int ActiveBookings { get; set; }
    public decimal TotalRevenue { get; set; }
}
