using System;
using Application.DTOs.RoomDtos;
using Application.DTOs.Statistics;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IRoomRepository
{
    Task<List<Room>> GetAllAsync();
    Task<Room?> GetByIdAsync(int id);
    Task<bool> RoomNumberExistsAsync(string roomNumber, int? excludeId = null);
    Task<List<Room>> GetFilteredAsync(RoomFilterRequest filter);
    Task<int> CountFilteredAsync(RoomFilterRequest filter);
    Task AddAsync(Room room);
    void Update(Room room);
    void Delete(Room room);
    Task SaveChangesAsync();
    Task<int> GetTotalRoomsAsync();
    Task<decimal> GetAveragePriceAsync();
    Task<int> GetTotalBookingsAsync();
    Task<List<TopRoomDto>> GetTopBookedRoomsAsync();
    Task<Room?> GetRoomWithDetailsAsync(int id);
    Task<List<TopBookedRoomDto>> GetTopBookedAsync(int top);
    Task<Room?> GetDetailByIdAsync(int id);
    Task<List<TopBookedRoomDto>> GetTop5BookedAsync();

}