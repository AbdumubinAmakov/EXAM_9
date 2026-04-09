using System;
using Application.Common;
using Application.DTOs.Reports;
using Application.DTOs.RoomDtos;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class ReportService(
    IBookingRepository bookingRepo,
    IRoomRepository roomRepo,
    IGuestRepository guestRepo,
    ILogger<ReportService> logger) : IReportService
{
    public async Task<Result<List<MonthlyRevenueDto>>> GetMonthlyRevenueAsync()
    {
        try
        {
            var result = await bookingRepo.GetMonthlyRevenueAsync(6);
            return Result<List<MonthlyRevenueDto>>.Success(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани monthly revenue");
            return Result<List<MonthlyRevenueDto>>.Failure("Хатогии дохилӣ рух дод");
        }
    }

    public async Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        try
        {
            var totalRooms = await roomRepo.CountFilteredAsync(new RoomFilterRequest
            {
                PageNumber = 1,
                PageSize = int.MaxValue
            });
            var totalGuests = (await guestRepo.GetAllAsync()).Count;
            var activeBookings = await bookingRepo.CountActiveAsync();
            var totalRevenue = await bookingRepo.GetTotalRevenueAsync();

            var dto = new DashboardStatisticsDto
            {
                TotalRooms = totalRooms,
                TotalGuests = totalGuests,
                ActiveBookings = activeBookings,
                TotalRevenue = totalRevenue
            };

            return Result<DashboardStatisticsDto>.Success(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Хатогӣ ҳангоми гирифтани dashboard statistics");
            return Result<DashboardStatisticsDto>.Failure("Хатогии дохилӣ рух дод");
        }
    }
}
