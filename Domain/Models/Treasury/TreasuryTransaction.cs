using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Treasury;

public class TreasuryTransaction : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    public int TreasuryId { get; set; }

    public int? WarehouseId { get; set; }
    
    public int? InvoiceId { get; set; }
    
    public decimal Amount { get; set; }
    
    public decimal LastBalance { get; set; }
    
    public TransactionType TreasuryTransactionType { get; set; }
    
    public TreasuryTransactionFrom TreasuryTransactionFrom { get; set; }
    
    public Invoice.Invoice? Invoice { get; set; }
    public Warehouse.Warehouse? Warehouse { get; set; }
    public Treasury? Treasury { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
    public  string? Note { get; set; }
}



