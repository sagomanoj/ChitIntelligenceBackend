using Microsoft.AspNetCore.Mvc;
using Backend.Dtos;
using Backend.Services;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculationsController : ControllerBase
{
    private readonly CalculationService _calculationService;

    public CalculationsController(CalculationService calculationService)
    {
        _calculationService = calculationService;
    }

    [HttpPost("profit")]
    public IActionResult CalculateProfit(ProfitCalculationRequest request)
    {
        var response = _calculationService.CalculateProfit(request);
        return Ok(response);
    }

    [HttpPost("reinvestment")]
    public IActionResult CalculateReinvestment(ReinvestmentCalculationRequest request)
    {
        var response = _calculationService.CalculateReinvestment(request);
        return Ok(response);
    }

    [HttpPost("recommendation")]
    public IActionResult GetRecommendation(RecommendationRequest request)
    {
        var recommendation = _calculationService.GetRecommendation(request.CurrentProfit, request.FutureProfit);
        return Ok(new { Recommendation = recommendation });
    }

    [HttpPost("detailed-recommendation")]
    public IActionResult GetDetailedRecommendation([FromBody] DetailedRecommendationRequest request)
    {
        var (bestTimeToBid, expectedDiscountRange) = _calculationService.GetDetailedRecommendation(
            request.ChitValue, request.CurrentAuctionAmount, request.CurrentTerm, request.TotalMembers);
        return Ok(new { BestTimeToBid = bestTimeToBid, ExpectedDiscountRange = expectedDiscountRange });
    }
}