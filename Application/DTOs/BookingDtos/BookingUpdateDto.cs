using System;
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.BookingDtos;


public class BookingUpdateDto
{
    public DateTime? CheckOut { get; set; }

    [Range(0, double.MaxValue)]
    public decimal TotalPrice { get; set; }
}
