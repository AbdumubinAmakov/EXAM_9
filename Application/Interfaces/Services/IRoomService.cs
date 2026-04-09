using System;
using Application.Common;
using Application.DTOs.RoomDtos;
using Application.DTOs.Statistics;
using Application.Result;

namespace Application.Interfaces.Services;

public interface IRoomService
{
    Task<Result<PageResult<RoomResponseDto>>> GetAllAsync(RoomFilterRequest filter);
    Task<Result<RoomResponseDto>> GetByIdAsync(int id);
    Task<Result<RoomResponseDto>> CreateAsync(RoomCreateDto dto);
    Task<Result<RoomResponseDto>> UpdateAsync(int id, RoomUpdateDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<RoomStatisticsDto>> GetStatisticsAsync();
    Task<Result<List<TopRoomDto>>> GetTopBookedAsync();
    Task<Result<RoomDetailsDto>> GetDetailsAsync(int id);
    Task<Result<List<TopBookedRoomDto>>> GetTop5BookedAsync();
    Task<Result<RoomDetailDto>> GetDetailByIdAsync(int id);
}