using System;
using Application.DTOs.RoomDtos;
using Application.DTOs.Statistics;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoomRepository(DataContext context) : IRoomRepository
{
    public async Task<List<Room>> GetAllAsync()
    {
        return await context.Rooms.Include(r => r.Category).Include(r => r.Bookings).ToListAsync();
    }

    public async Task<Room?> GetByIdAsync(int id)
    {
        return await context.Rooms.Include(r => r.Category).Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null)
    {
        return await context.Rooms.AnyAsync(r => r.RoomNumber == roomNumber && r.Id != excludeId);
    }

    public async Task<List<Room>> GetFilteredAsync(RoomFilterRequest filter)
    {
        var query = context.Rooms.Include(r => r.Category).AsQueryable();

        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.Price <= filter.MaxPrice.Value);

        if (filter.Capacity.HasValue)
            query = query.Where(r => r.Capacity >= filter.Capacity.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(r => r.CategoryId == filter.CategoryId.Value);

        return await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
    }

    public async Task<int> CountFilteredAsync(RoomFilterRequest filter)
    {
        var query = context.Rooms.AsQueryable();

        if (filter.MinPrice.HasValue)
            query = query.Where(r => r.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(r => r.Price <= filter.MaxPrice.Value);

        if (filter.Capacity.HasValue)
            query = query.Where(r => r.Capacity >= filter.Capacity.Value);

        if (filter.CategoryId.HasValue)
            query = query.Where(r => r.CategoryId == filter.CategoryId.Value);

        return await query.CountAsync();
    }
    public async Task<int> GetTotalRoomsAsync()
    {
        return await context.Rooms.CountAsync();
    }

    public async Task<decimal> GetAveragePriceAsync()
    {
        if (!await context.Rooms.AnyAsync())
            return 0;

        return await context.Rooms.AverageAsync(x => x.Price);
    }
    public async Task<int> GetTotalBookingsAsync()
    {
        return await context.Rooms.SumAsync(r => r.Bookings.Count);
    }

    public async Task<List<TopRoomDto>> GetTopBookedRoomsAsync()
    {
        return await context.Rooms
            .Select(r => new TopRoomDto
            {
                RoomNumber = r.RoomNumber,
                TotalBookings = r.Bookings.Count
            })
            .OrderByDescending(r => r.TotalBookings)
            .Take(5)
            .ToListAsync();
    }
    public async Task<Room?> GetRoomWithDetailsAsync(int id)
    {
        return await context.Rooms
            .Include(r => r.Category)
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
    public async Task<List<TopBookedRoomDto>> GetTopBookedAsync(int top)
        => await context.Rooms
            .Select(r => new TopBookedRoomDto
            {
                RoomNumber = r.RoomNumber,
                TotalBookings = r.Bookings.Count
            })
            .OrderByDescending(x => x.TotalBookings)
            .Take(top)
            .ToListAsync();

    public async Task<Room?> GetDetailByIdAsync(int id)
        => await context.Rooms
            .Include(r => r.Category)
            .Include(r => r.Bookings)
                .ThenInclude(b => b.Guest)
            .FirstOrDefaultAsync(r => r.Id == id);

    
    public async Task AddAsync(Room room) => await context.Rooms.AddAsync(room);
    public void Update(Room room) => context.Rooms.Update(room);
    public void Delete(Room room) => context.Rooms.Remove(room);
    public async Task SaveChangesAsync() => await context.SaveChangesAsync();

    public Task<List<TopBookedRoomDto>> GetTop5BookedAsync()
    {
        throw new NotImplementedException();
    }
}