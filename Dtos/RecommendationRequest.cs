using System;

namespace Backend.Dtos;

public class RecommendationRequest
{
    public decimal CurrentProfit { get; set; }
    public decimal FutureProfit { get; set; }
}