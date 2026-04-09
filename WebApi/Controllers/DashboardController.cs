using System;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(IReportService reportService) : ControllerBase
{
    // GET /api/dashboard/statistics
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await reportService.GetDashboardStatisticsAsync();
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }
}

