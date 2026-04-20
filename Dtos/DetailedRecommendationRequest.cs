using System;

namespace Backend.Dtos;

public class DetailedRecommendationRequest
{
    public decimal ChitValue { get; set; }
    public decimal CurrentAuctionAmount { get; set; }
    public int CurrentTerm { get; set; }
    public int TotalMembers { get; set; }
}