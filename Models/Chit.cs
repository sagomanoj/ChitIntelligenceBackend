using System;

namespace Backend.Models;

public class Chit
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal ChitValue { get; set; }
    public int TotalMembers { get; set; }
    public decimal InstallmentAmount { get; set; }
    public int OrganizerPayoutTerm { get; set; }
    public int DividendDistributionType { get; set; } // 1: ALL_MEMBERS, 2: NON_PRIZED_ONLY
    public DateTime? StartDate { get; set; }
    public List<ChitTerm> Terms { get; set; } = new();
}