using System;
using Application.DTOs.GuestDtos;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IGuestRepository
{
    Task<List<Guest>> GetAllAsync();
    Task<Guest?> GetByIdAsync(int id);
    Task<bool> PhoneExistsAsync(string phone, int? excludeId = null);
    Task<bool> HasBookingsAsync(int guestId);
    Task AddAsync(Guest guest);
    void Update(Guest guest);
    void Delete(Guest guest);
    Task SaveChangesAsync();
    Task<List<TopVisitorDto>> GetTopVisitorsAsync(int top);
}