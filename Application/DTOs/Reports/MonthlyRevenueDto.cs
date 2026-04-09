using System;

namespace Application.DTOs.Reports;

public class MonthlyRevenueDto
{
    public string Month { get; set; } = string.Empty; // "2025-03"
    public decimal Revenue { get; set; }
}
