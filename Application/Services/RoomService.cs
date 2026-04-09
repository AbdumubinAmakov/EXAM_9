using Application.Common;
using Application.DTOs.BookingDtos;
using Application.DTOs.RoomDtos;
using Application.DTOs.Statistics;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Result;
using Domain.Entities;
using Microsoft.Extensions.Logging;
namespace Application.Services;

public class RoomService(IRoomRepository roomRepo, ICategoryRepository categoryRepo, ILogger<RoomService> logger) : IRoomService
{
    public async Task<Result<PageResult<RoomResponseDto>>> GetAllAsync(RoomFilterRequest filter)
    {
        try
        {
            var rooms = await roomRepo.GetFilteredAsync(filter);
            var totalCount = await roomRepo.CountFilteredAsync(filter);

            var items = rooms.Select(r => new RoomResponseDto
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Price = r.Price,
                Capacity = r.Capacity,
                CategoryName = r.Category?.Name ?? ""
            }).ToList();

            var result = new PageResult<RoomResponseDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };

            return Result<PageResult<RoomResponseDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани рӯйхати утоқҳо");
            return Result<PageResult<RoomResponseDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<RoomResponseDto>> GetByIdAsync(int id)
    {
        try
        {
            var room = await roomRepo.GetByIdAsync(id);
            if (room == null)
                return Result<RoomResponseDto>.NotFound($"Утоқ бо Id={id} ёфт нашуд");

            var dto = new RoomResponseDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Price = room.Price,
                Capacity = room.Capacity,
                CategoryName = room.Category?.Name ?? ""
            };

            return Result<RoomResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани утоқ Id={Id}", id);
            return Result<RoomResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<RoomResponseDto>> CreateAsync(RoomCreateDto dto)
    {
        try
        {
            var category = await categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
                return Result<RoomResponseDto>.NotFound($"Категория бо Id={dto.CategoryId} ёфт нашуд");

            var exists = await roomRepo.RoomNumberExistsAsync(dto.RoomNumber);
            if (exists)
                return Result<RoomResponseDto>.Conflict($"Утоқ бо рақами {dto.RoomNumber} аллакай мавҷуд аст");

            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                Price = dto.Price,
                Capacity = dto.Capacity,
                CategoryId = dto.CategoryId
            };

            await roomRepo.AddAsync(room);
            await roomRepo.SaveChangesAsync();

            var response = new RoomResponseDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Price = room.Price,
                Capacity = room.Capacity,
                CategoryName = category.Name
            };

            return Result<RoomResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми сохтани утоқ");
            return Result<RoomResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<RoomResponseDto>> UpdateAsync(int id, RoomUpdateDto dto)
    {
        try
        {
            var room = await roomRepo.GetByIdAsync(id);
            if (room == null)
                return Result<RoomResponseDto>.NotFound($"Утоқ бо Id={id} ёфт нашуд");

            var category = await categoryRepo.GetByIdAsync(dto.CategoryId);
            if (category == null)
                return Result<RoomResponseDto>.NotFound($"Категория бо Id={dto.CategoryId} ёфт нашуд");

            var exists = await roomRepo.RoomNumberExistsAsync(dto.RoomNumber, id);
            if (exists)
                return Result<RoomResponseDto>.Conflict($"Рақами {dto.RoomNumber} аллакай истифода мешавад");

            room.RoomNumber = dto.RoomNumber;
            room.Price = dto.Price;
            room.Capacity = dto.Capacity;
            room.CategoryId = dto.CategoryId;

            roomRepo.Update(room);
            await roomRepo.SaveChangesAsync();

            var response = new RoomResponseDto
            {
                Id = room.Id,
                RoomNumber = room.RoomNumber,
                Price = room.Price,
                Capacity = room.Capacity,
                CategoryName = category.Name
            };

            return Result<RoomResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми навсозии утоқ Id={Id}", id);
            return Result<RoomResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var room = await roomRepo.GetByIdAsync(id);
            if (room == null)
                return Result<bool>.NotFound($"Утоқ бо Id={id} ёфт нашуд");

            if (room.Bookings.Any(b => b.CheckOut == null))
                return Result<bool>.Conflict("Ин утоқ ҳоло истифода мешавад ва нест карда намешавад");

            roomRepo.Delete(room);
            await roomRepo.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми нест кардани утоқ Id={Id}", id);
            return Result<bool>.Failure("Хатогии дохилӣ рух дод");
        }
    }


    public async Task<Result<RoomStatisticsDto>> GetStatisticsAsync()
    {
        var dto = new RoomStatisticsDto
        {
            TotalRooms = await roomRepo.GetTotalRoomsAsync(),
            AveragePrice = await roomRepo.GetAveragePriceAsync(),
            TotalBookings = await roomRepo.GetTotalBookingsAsync()
        };

        return Result<RoomStatisticsDto>.Success(dto);
    }
    public async Task<Result<List<TopRoomDto>>> GetTopBookedAsync()
    {
        var data = await roomRepo.GetTopBookedRoomsAsync();
        return Result<List<TopRoomDto>>.Success(data);
    }
    public async Task<Result<RoomDetailsDto>> GetDetailsAsync(int id)
    {
        var room = await roomRepo.GetRoomWithDetailsAsync(id);

        if (room == null)
            return Result<RoomDetailsDto>.NotFound("Not found");

        var dto = new RoomDetailsDto
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            Category = room.Category?.Name ?? "",
            Bookings = room.Bookings.Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomNumber = room.RoomNumber,
                GuestFullName = b.Guest.FullName,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice
            }).ToList()
        };

        return Result<RoomDetailsDto>.Success(dto);
    }

public async Task<Result<List<TopBookedRoomDto>>> GetTop5BookedAsync()
{
    try
    {
        var result = await roomRepo.GetTopBookedAsync(5);
        return Result<List<TopBookedRoomDto>>.Success(result);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Хатогӣ ҳангоми гирифтани top-booked утоқҳо");
        return Result<List<TopBookedRoomDto>>.Failure("Хатогии дохилӣ рух дод");
    }
}

public async Task<Result<RoomDetailDto>> GetDetailByIdAsync(int id)
{
    try
    {
        var room = await roomRepo.GetDetailByIdAsync(id);
        if (room == null)
            return Result<RoomDetailDto>.NotFound($"Утоқ бо Id={id} ёфт нашуд");

        var dto = new RoomDetailDto
        {
            Id = room.Id,
            RoomNumber = room.RoomNumber,
            Price = room.Price,
            Capacity = room.Capacity,
            Category = room.Category?.Name ?? "",
            Bookings = room.Bookings.Select(b => new BookingInRoomDto
            {
                Id = b.Id,
                GuestFullName = b.Guest?.FullName ?? "",
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice
            }).ToList()
        };

        return Result<RoomDetailDto>.Success(dto);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Хатогӣ ҳангоми гирифтани details утоқ Id={Id}", id);
        return Result<RoomDetailDto>.Failure("Хатогии дохилӣ рух дод");
    }
}

}