using System;

namespace Application.DTOs.Dashboard;

public class DashboardDto
{

    public int TotalRooms { get; set; }
    public int TotalGuests { get; set; }
    public int ActiveBookings { get; set; }
    public decimal TotalRevenue { get; set; }
}
