using System;
using Application.Common;
using Application.DTOs.Reports;

namespace Application.Interfaces.Services;

public interface IReportService
{
    Task<Result<List<MonthlyRevenueDto>>> GetMonthlyRevenueAsync();
    Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync();
}