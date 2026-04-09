using System;
using Application.Result;

namespace Application.DTOs.RoomDtos;

public class RoomFilterRequest : PageRequest
{
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int? Capacity { get; set; }
    public int? CategoryId { get; set; }
}
