using System;
using Application.DTOs.GuestDtos;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GuestRepository(DataContext context) : IGuestRepository
{
    public async Task<List<Guest>> GetAllAsync()
    {
        return await context.Guests.ToListAsync();
    }

    public async Task<Guest?> GetByIdAsync(int id)
    {
        return await context.Guests.Include(g => g.Bookings).FirstOrDefaultAsync(g => g.Id == id);
    }

    public async Task<bool> PhoneExistsAsync(string phone, int? excludeId = null)
    {
        return await context.Guests.AnyAsync(g => g.Phone == phone && g.Id != excludeId);
    }

    public async Task<bool> HasBookingsAsync(int guestId)
    {
        return await context.Bookings.AnyAsync(b => b.GuestId == guestId);
    }
    public async Task<List<TopVisitorDto>> GetTopVisitorsAsync(int top)
    => await context.Guests
        .Select(g => new TopVisitorDto
        {
            Id = g.Id,
            FullName = g.FullName,
            Phone = g.Phone,
            TotalBookings = g.Bookings.Count
        })
        .OrderByDescending(x => x.TotalBookings)
        .Take(top)
        .ToListAsync();

    public async Task AddAsync(Guest guest) => await context.Guests.AddAsync(guest);
    public void Update(Guest guest) => context.Guests.Update(guest);
    public void Delete(Guest guest) => context.Guests.Remove(guest);
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();
}
