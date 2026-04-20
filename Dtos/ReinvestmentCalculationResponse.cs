using System;

namespace Backend.Dtos;

public class ReinvestmentCalculationResponse
{
    public decimal MonthlyInterest { get; set; }
    public decimal TotalInterest { get; set; }
    public decimal OutOfPocket { get; set; }
    public string CoverageStatus { get; set; } = string.Empty;
}