using System;
using Application.Common;
using Application.DTOs.BookingDtos;

namespace Application.Interfaces.Services;

public interface IBookingService
{
    Task<Result<List<BookingResponseDto>>> GetAllAsync();
    Task<Result<BookingResponseDto>> GetByIdAsync(int id);
    Task<Result<BookingResponseDto>> CreateAsync(BookingCreateDto dto);
    Task<Result<BookingResponseDto>> CheckOutAsync(int id);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<List<BookingResponseDto>>> GetActiveAsync();
    Task<Result<List<BookingHistoryDto>>> GetGuestHistoryAsync(int guestId);
}
