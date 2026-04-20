using System;

namespace Backend.Dtos;

public class ReinvestmentCalculationRequest
{
    public decimal WinningAmount { get; set; }
    public decimal? InterestPercent { get; set; }
    public decimal? InterestRupee { get; set; }
    public int RemainingTerms { get; set; }
    public decimal InstallmentAmount { get; set; }
}