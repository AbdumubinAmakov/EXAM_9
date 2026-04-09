using System;
using Application.DTOs.BookingDtos;

namespace Application.DTOs.RoomDtos;

public class RoomDetailsDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; }=string.Empty;
    public string Category { get; set; }=string.Empty;
    public List<BookingResponseDto> Bookings { get; set; }=new List<BookingResponseDto>();
}
