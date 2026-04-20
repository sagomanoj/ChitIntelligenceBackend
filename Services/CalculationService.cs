using Backend.Dtos;

namespace Backend.Services;

public class CalculationService
{
    public ProfitCalculationResponse CalculateProfit(ProfitCalculationRequest request)
    {
        int frequencyInMonths = Math.Max(1, request.FrequencyInMonths);
        int remainingTerms = Math.Max(0, request.TotalMembers - request.CurrentTermNumber);
        decimal installmentAmount = request.TotalMembers > 0 ? request.ChitValue / request.TotalMembers : 0;
        decimal futureInvestment = installmentAmount * remainingTerms;
        decimal discountAmount = request.WinningAmount;
        decimal agentCommissionAmount = request.ChitValue * request.AgentCommissionPercent / 100;
        decimal takeHomeAmount = request.ChitValue - discountAmount - agentCommissionAmount;

        decimal annualRate = ResolveAnnualInterestRate(request.InterestPercent, request.InterestRupee);
        decimal interestRupee = annualRate / 12;
        decimal monthlyInterest = request.EnableReinvestment ? takeHomeAmount * annualRate / 12 / 100 : 0;
        decimal interestPerTerm = monthlyInterest * frequencyInMonths;
        decimal totalReinvestmentInterest = interestPerTerm * remainingTerms;
        decimal extraPaymentPerTerm = request.EnableReinvestment
            ? Math.Max(0, installmentAmount - interestPerTerm)
            : installmentAmount;
        decimal totalExtraPayment = extraPaymentPerTerm * remainingTerms;
        decimal totalInvestment = request.PastInvestment + futureInvestment;
        decimal netProfit = takeHomeAmount - totalInvestment;
        decimal profitPercentage = totalInvestment > 0 ? netProfit / totalInvestment * 100 : 0;
        string coverageStatus = !request.EnableReinvestment
            ? "NOT_APPLICABLE"
            : interestPerTerm >= installmentAmount ? "FULLY_COVERED" : "PARTIAL";

        return new ProfitCalculationResponse
        {
            NetProfit = ToCurrency(netProfit),
            ProfitPercentage = decimal.Round(profitPercentage, 2, MidpointRounding.AwayFromZero),
            Status = netProfit >= 0 ? "PROFIT" : "LOSS",
            TakeHomeAmount = ToCurrency(takeHomeAmount),
            AuctionAmount = ToCurrency(request.WinningAmount),
            DiscountAmount = ToCurrency(discountAmount),
            AgentCommissionPercent = request.AgentCommissionPercent,
            AgentCommissionAmount = ToCurrency(agentCommissionAmount),
            PastInvestment = ToCurrency(request.PastInvestment),
            FutureInvestment = ToCurrency(futureInvestment),
            TotalInvestment = ToCurrency(totalInvestment),
            InstallmentAmount = ToCurrency(installmentAmount),
            RemainingTerms = remainingTerms,
            FrequencyInMonths = frequencyInMonths,
            ReinvestmentEnabled = request.EnableReinvestment,
            AnnualInterestPercent = annualRate,
            InterestRupee = interestRupee,
            MonthlyInterest = ToCurrency(monthlyInterest),
            InterestPerTerm = ToCurrency(interestPerTerm),
            TotalReinvestmentInterest = ToCurrency(totalReinvestmentInterest),
            ExtraPaymentPerTerm = ToCurrency(extraPaymentPerTerm),
            TotalExtraPayment = ToCurrency(totalExtraPayment),
            CoverageStatus = coverageStatus
        };
    }

    public ReinvestmentCalculationResponse CalculateReinvestment(ReinvestmentCalculationRequest request)
    {
        decimal annualRate = ResolveAnnualInterestRate(request.InterestPercent, request.InterestRupee);
        decimal monthlyInterest = (request.WinningAmount * annualRate) / 12 / 100;
        decimal totalInterest = monthlyInterest * request.RemainingTerms;
        decimal remainingPayment = request.InstallmentAmount * request.RemainingTerms;
        decimal outOfPocket = remainingPayment - totalInterest;
        string coverageStatus = monthlyInterest >= request.InstallmentAmount ? "FULLY_COVERED" : "PARTIAL";
        return new ReinvestmentCalculationResponse
        {
            MonthlyInterest = monthlyInterest,
            TotalInterest = totalInterest,
            OutOfPocket = outOfPocket,
            CoverageStatus = coverageStatus
        };
    }

    // Placeholder for recommendation
    public string GetRecommendation(decimal currentProfit, decimal futureProfit)
    {
        return currentProfit > futureProfit ? "BID NOW" : "WAIT";
    }

    public (string bestTimeToBid, string expectedDiscountRange) GetDetailedRecommendation(decimal chitValue, decimal currentAuctionAmount, int currentTerm, int totalMembers)
    {
        decimal currentDiscountPercent = (currentAuctionAmount / chitValue) * 100;
        int remainingTerms = totalMembers - currentTerm;
        decimal averageExpectedDiscount = 15.0m; // Assume 15% average discount

        string bestTimeToBid = currentDiscountPercent > averageExpectedDiscount ? "NOW" : "WAIT";
        string expectedDiscountRange = $"{Math.Max(5, averageExpectedDiscount - 5)}% - {averageExpectedDiscount + 5}%";

        return (bestTimeToBid, expectedDiscountRange);
    }

    private static decimal ResolveAnnualInterestRate(decimal? interestPercent, decimal? interestRupee)
    {
        if (interestRupee.HasValue)
        {
            return interestRupee.Value * 12;
        }

        if (interestPercent.HasValue)
        {
            return interestPercent.Value;
        }

        return 24;
    }

    private static decimal ToCurrency(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
