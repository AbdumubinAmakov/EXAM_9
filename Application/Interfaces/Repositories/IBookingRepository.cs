using System;
using Application.DTOs.Reports;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookingRepository
{
    Task<List<Booking>> GetAllAsync();
    Task<Booking?> GetByIdAsync(int id);
    Task<bool> RoomIsBookedAsync(int roomId, DateTime checkIn, DateTime? checkOut, int? excludeId = null);
    Task AddAsync(Booking booking);
    void Update(Booking booking);
    void Delete(Booking booking);
    Task SaveChangesAsync();
    Task<List<Booking>> GetByGuestIdAsync(int guestId);
    Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int months);
    Task<int> CountActiveAsync();
    Task<decimal> GetTotalRevenueAsync();
}