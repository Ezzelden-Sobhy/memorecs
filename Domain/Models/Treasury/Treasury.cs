using Domain.Models.Base;

namespace Domain.Models.Treasury;

public class Treasury : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    public decimal Balance { get; set; }
    
    public decimal LastBalance { get; set; }

    public ICollection<TreasuryTransaction>? TreasuryTransactions { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
    
}