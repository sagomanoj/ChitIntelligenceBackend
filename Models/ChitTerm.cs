using System;

namespace Backend.Models;

public class ChitTerm
{
    public Guid Id { get; set; }
    public Guid ChitId { get; set; }
    public int TermNumber { get; set; }
    public decimal WinningAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public bool IsSelfPrized { get; set; }
}