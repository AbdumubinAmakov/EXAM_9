using System;

namespace Application.DTOs.RoomDtos;

public class BookingInRoomDto
{

    public int Id { get; set; }
    public string GuestFullName { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
}
