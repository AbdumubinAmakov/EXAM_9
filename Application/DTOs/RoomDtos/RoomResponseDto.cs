using System;

namespace Application.DTOs.RoomDtos;

public class RoomResponseDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Capacity { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}