using System;

namespace Application.DTOs.GuestDtos;

public class TopVisitorDto
{

    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int TotalBookings { get; set; }
}
