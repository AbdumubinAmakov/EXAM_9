using System;
using Application.Common;
using Application.DTOs.BookingDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class BookingService(
    IBookingRepository bookingRepo,
    IRoomRepository roomRepo,
    IGuestRepository guestRepo,
    ILogger<BookingService> logger) : IBookingService
{
    public async Task<Result<List<BookingResponseDto>>> GetAllAsync()
    {
        try
        {
            var bookings = await bookingRepo.GetAllAsync();
            var result = bookings.Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomNumber = b.Room?.RoomNumber ?? "",
                GuestFullName = b.Guest?.FullName ?? "",
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice
            }).ToList();

            return Result<List<BookingResponseDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани бронкуниҳо");
            return Result<List<BookingResponseDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<BookingResponseDto>> GetByIdAsync(int id)
    {
        try
        {
            var booking = await bookingRepo.GetByIdAsync(id);
            if (booking == null)
                return Result<BookingResponseDto>.NotFound($"Бронкунӣ бо Id={id} ёфт нашуд");

            var dto = new BookingResponseDto
            {
                Id = booking.Id,
                RoomNumber = booking.Room?.RoomNumber ?? "",
                GuestFullName = booking.Guest?.FullName ?? "",
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                TotalPrice = booking.TotalPrice
            };

            return Result<BookingResponseDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани бронкунӣ Id={Id}", id);
            return Result<BookingResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<BookingResponseDto>> CreateAsync(BookingCreateDto dto)
    {
        try
        {
            if (dto.CheckIn < DateTime.Today)
                return Result<BookingResponseDto>.ValidationError("Санаи ворид шудан наметавонад дар гузашта бошад");

            if (dto.CheckOut.HasValue && dto.CheckOut <= dto.CheckIn)
                return Result<BookingResponseDto>.ValidationError("Санаи баромадан бояд аз санаи ворид шудан дертар бошад");

            var room = await roomRepo.GetByIdAsync(dto.RoomId);
            if (room == null)
                return Result<BookingResponseDto>.NotFound($"Утоқ бо Id={dto.RoomId} ёфт нашуд");

            var guest = await guestRepo.GetByIdAsync(dto.GuestId);
            if (guest == null)
                return Result<BookingResponseDto>.NotFound($"Меҳмон бо Id={dto.GuestId} ёфт нашуд");

            var isBooked = await bookingRepo.RoomIsBookedAsync(dto.RoomId, dto.CheckIn, dto.CheckOut);
            if (isBooked)
                return Result<BookingResponseDto>.Conflict("Ин утоқ дар санаи дархостшуда банд аст");

            decimal totalPrice = 0;
            if (dto.CheckOut.HasValue)
            {
                var nights = (dto.CheckOut.Value - dto.CheckIn).Days;
                totalPrice = nights * room.Price;
            }

            var booking = new Booking
            {
                RoomId = dto.RoomId,
                GuestId = dto.GuestId,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                TotalPrice = totalPrice
            };

            await bookingRepo.AddAsync(booking);
            await bookingRepo.SaveChangesAsync();

            var response = new BookingResponseDto
            {
                Id = booking.Id,
                RoomNumber = room.RoomNumber,
                GuestFullName = guest.FullName,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                TotalPrice = booking.TotalPrice
            };

            return Result<BookingResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми сохтани бронкунӣ");
            return Result<BookingResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<BookingResponseDto>> CheckOutAsync(int id)
    {
        try
        {
            var booking = await bookingRepo.GetByIdAsync(id);
            if (booking == null)
                return Result<BookingResponseDto>.NotFound($"Бронкунӣ бо Id={id} ёфт нашуд");

            if (booking.CheckOut != null)
                return Result<BookingResponseDto>.Conflict("Меҳмон аллакай баромадааст");

            booking.CheckOut = DateTime.Now;
            var nights = (booking.CheckOut.Value - booking.CheckIn).Days;
            if (nights < 1) nights = 1;
            booking.TotalPrice = nights * (booking.Room?.Price ?? 0);

            bookingRepo.Update(booking);
            await bookingRepo.SaveChangesAsync();

            var response = new BookingResponseDto
            {
                Id = booking.Id,
                RoomNumber = booking.Room?.RoomNumber ?? "",
                GuestFullName = booking.Guest?.FullName ?? "",
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                TotalPrice = booking.TotalPrice
            };

            return Result<BookingResponseDto>.Success(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми checkout Id={Id}", id);
            return Result<BookingResponseDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            var booking = await bookingRepo.GetByIdAsync(id);
            if (booking == null)
                return Result<bool>.NotFound($"Бронкунӣ бо Id={id} ёфт нашуд");

            if (booking.CheckOut == null)
                return Result<bool>.Conflict("Бронкунии фаъол нест карда намешавад. Аввал checkout кунед");

            bookingRepo.Delete(booking);
            await bookingRepo.SaveChangesAsync();

            return Result<bool>.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми нест кардани бронкунӣ Id={Id}", id);
            return Result<bool>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<List<BookingResponseDto>>> GetActiveAsync()
    {
        var bookings = await bookingRepo.GetAllAsync();

        var data = bookings
            .Where(x => x.CheckOut == null)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                RoomNumber = b.Room?.RoomNumber ?? "",
                GuestFullName = b.Guest?.FullName ?? "",
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice
            }).ToList();

        return Result<List<BookingResponseDto>>.Success(data);
    }

    public async Task<Result<List<BookingHistoryDto>>> GetGuestHistoryAsync(int guestId)
    {
        try
        {
            var guest = await guestRepo.GetByIdAsync(guestId);
            if (guest == null)
                return Result<List<BookingHistoryDto>>.NotFound($"Меҳмон бо Id={guestId} ёфт нашуд");

            var bookings = await bookingRepo.GetByGuestIdAsync(guestId);

            var result = bookings.Select(b => new BookingHistoryDto
            {
                Id = b.Id,
                RoomNumber = b.Room?.RoomNumber ?? "",
                CategoryName = b.Room?.Category?.Name ?? "",
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                TotalPrice = b.TotalPrice
            }).ToList();

            return Result<List<BookingHistoryDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани таърихи меҳмон Id={Id}", guestId);
            return Result<List<BookingHistoryDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }
}
