using System;
using Application.Common;
using Application.DTOs.GuestDtos;

namespace Application.Interfaces.Services;

public interface IGuestService
{
    Task<Result<List<GuestResponseDto>>> GetAllAsync();
    Task<Result<GuestResponseDto>> GetByIdAsync(int id);
    Task<Result<GuestResponseDto>> CreateAsync(GuestCreateDto dto);
    Task<Result<GuestResponseDto>> UpdateAsync(int id, GuestUpdateDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<List<TopVisitorDto>>> GetTopVisitorsAsync();
}