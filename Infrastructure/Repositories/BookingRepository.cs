using System;
using Application.DTOs.Reports;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookingRepository(DataContext context) : IBookingRepository
{
    public async Task<List<Booking>> GetAllAsync()
    {
        return await context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .ToListAsync();
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        return await context.Bookings
                .Include(b => b.Room)
                .Include(b => b.Guest)
                .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<bool> RoomIsBookedAsync(int roomId, DateTime checkIn, DateTime? checkOut, int? excludeId = null)
    {
        return await context.Bookings.AnyAsync(b =>
                b.RoomId == roomId &&
                b.Id != excludeId &&
                b.CheckOut == null || // ҳоло дар меҳмонхона
                (b.CheckIn < (checkOut ?? DateTime.MaxValue) && (b.CheckOut ?? DateTime.MaxValue) > checkIn));
    }

    public async Task AddAsync(Booking booking) => await context.Bookings.AddAsync(booking);
    public void Update(Booking booking) => context.Bookings.Update(booking);
    public void Delete(Booking booking) => context.Bookings.Remove(booking);
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
    public async Task<List<Booking>> GetByGuestIdAsync(int guestId)
    => await context.Bookings
        .Include(b => b.Room)
            .ThenInclude(r => r!.Category)
        .Include(b => b.Guest)
        .Where(b => b.GuestId == guestId)
        .OrderByDescending(b => b.CheckIn)
        .ToListAsync();

public async Task<List<MonthlyRevenueDto>> GetMonthlyRevenueAsync(int months)
{
    var fromDate = DateTime.Today.AddMonths(-months);

    return await context.Bookings
        .Where(b => b.CheckIn >= fromDate && b.TotalPrice > 0)
        .GroupBy(b => new { b.CheckIn.Year, b.CheckIn.Month })
        .Select(g => new MonthlyRevenueDto
        {
            Month = $"{g.Key.Year}-{g.Key.Month:D2}",
            Revenue = g.Sum(b => b.TotalPrice)
        })
        .OrderBy(x => x.Month)
        .ToListAsync();
}

public async Task<int> CountActiveAsync()
    => await context.Bookings.CountAsync(b => b.CheckOut == null);

public async Task<decimal> GetTotalRevenueAsync()
    => await context.Bookings.SumAsync(b => b.TotalPrice);
}
