using System;

namespace Application.Filters;

public class RoomFilter
{
    public string? RoomNumber { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
}
