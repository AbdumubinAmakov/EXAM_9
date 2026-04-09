using System;

namespace Domain.Entities;

public class Guest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Nationality { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}