using System;
using Application.Common;
using Application.DTOs.GuestDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class GuestService(IGuestRepository guestRepo, ILogger<GuestService> logger) : IGuestService
{
    public async Task<Result<List<GuestResponseDto>>> GetAllAsync()
    {
        try
        {
            var guests = await guestRepo.GetAllAsync();
            var result = guests.Select(g => new GuestResponseDto
            {
                Id = g.Id,
                FullName = g.FullName,
                Phone = g.Phone,
                Nationality = g.Nationality
            }).ToList();

            return Result<List<GuestResponseDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани меҳмонон");
            return Result<List<GuestResponseDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<GuestResponseDto>> GetByIdAsync(int id)
    {
        try
        {
            var guest = await guestRepo.GetByIdAsync(id);
            if (guest == null)
                return Result<GuestResponseDto>.NotFound($"Меҳмон бо Id={id} ёфт нашуд");

            var dto = new GuestResponseDto
            {
                Id = guest.Id,
                FullName = guest.FullName,
                Phone = guest.Phone,
                Nationality = guest.Nationality
            };

            return Result<GuestResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани меҳмон Id={Id}", id);
            return Result<GuestResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<GuestResponseDto>> CreateAsync(GuestCreateDto dto)
    {
        try
        {
            var phoneExists = await guestRepo.PhoneExistsAsync(dto.Phone);
            if (phoneExists)
                return Result<GuestResponseDto>.Conflict($"Телефони {dto.Phone} аллакай қайд шудааст");

            var guest = new Guest
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Nationality = dto.Nationality
            };

            await guestRepo.AddAsync(guest);
            await guestRepo.SaveChangesAsync();

            var response = new GuestResponseDto
            {
                Id = guest.Id,
                FullName = guest.FullName,
                Phone = guest.Phone,
                Nationality = guest.Nationality
            };

            return Result<GuestResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми сохтани меҳмон");
            return Result<GuestResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<GuestResponseDto>> UpdateAsync(int id, GuestUpdateDto dto)
    {
        try
        {
            var guest = await guestRepo.GetByIdAsync(id);
            if (guest == null)
                return Result<GuestResponseDto>.NotFound($"Меҳмон бо Id={id} ёфт нашуд");

            var phoneExists = await guestRepo.PhoneExistsAsync(dto.Phone, id);
            if (phoneExists)
                return Result<GuestResponseDto>.Conflict($"Телефони {dto.Phone} аллакай истифода мешавад");

            guest.FullName = dto.FullName;
            guest.Phone = dto.Phone;
            guest.Nationality = dto.Nationality;

            guestRepo.Update(guest);
            await guestRepo.SaveChangesAsync();

            var response = new GuestResponseDto
            {
                Id = guest.Id,
                FullName = guest.FullName,
                Phone = guest.Phone,
                Nationality = guest.Nationality
            };

            return Result<GuestResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми навсозии меҳмон Id={Id}", id);
            return Result<GuestResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var guest = await guestRepo.GetByIdAsync(id);
            if (guest == null)
                return Result<bool>.NotFound($"Меҳмон бо Id={id} ёфт нашуд");

            var hasBookings = await guestRepo.HasBookingsAsync(id);
            if (hasBookings)
                return Result<bool>.Conflict("Ин меҳмон бронкуниҳо дорад ва нест карда намешавад");

            guestRepo.Delete(guest);
            await guestRepo.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми нест кардани меҳмон Id={Id}", id);
            return Result<bool>.Failure("Хатогии дохилӣ рух дод");
        }
    }
    public async Task<Result<List<TopVisitorDto>>> GetTopVisitorsAsync()
{
    try
    {
        var result = await guestRepo.GetTopVisitorsAsync(3);
        return Result<List<TopVisitorDto>>.Success(result);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Хатогӣ ҳангоми гирифтани top visitors");
        return Result<List<TopVisitorDto>>.Failure("Хатогии дохилӣ рух дод");
    }
}
}
