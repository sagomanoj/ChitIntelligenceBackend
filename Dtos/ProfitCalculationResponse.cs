using System;

namespace Backend.Dtos;

public class ProfitCalculationResponse
{
    public decimal NetProfit { get; set; }
    public decimal ProfitPercentage { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TakeHomeAmount { get; set; }
    public decimal AuctionAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal AgentCommissionPercent { get; set; }
    public decimal AgentCommissionAmount { get; set; }
    public decimal PastInvestment { get; set; }
    public decimal FutureInvestment { get; set; }
    public decimal TotalInvestment { get; set; }
    public decimal InstallmentAmount { get; set; }
    public int RemainingTerms { get; set; }
    public int FrequencyInMonths { get; set; }
    public bool ReinvestmentEnabled { get; set; }
    public decimal AnnualInterestPercent { get; set; }
    public decimal InterestRupee { get; set; }
    public decimal MonthlyInterest { get; set; }
    public decimal InterestPerTerm { get; set; }
    public decimal TotalReinvestmentInterest { get; set; }
    public decimal ExtraPaymentPerTerm { get; set; }
    public decimal TotalExtraPayment { get; set; }
    public string CoverageStatus { get; set; } = string.Empty;
}
