using System;

namespace Backend.Dtos;

public class ProfitCalculationRequest
{
    public decimal ChitValue { get; set; }
    public decimal WinningAmount { get; set; }
    public int CurrentTermNumber { get; set; }
    public int TotalMembers { get; set; }
    public int DividendDistributionType { get; set; }
    public decimal PastDividend { get; set; }
    public decimal PastInvestment { get; set; }
    public int FrequencyInMonths { get; set; } = 1;
    public decimal AgentCommissionPercent { get; set; }
    public bool EnableReinvestment { get; set; } = true;
    public decimal? InterestPercent { get; set; }
    public decimal? InterestRupee { get; set; }
}
