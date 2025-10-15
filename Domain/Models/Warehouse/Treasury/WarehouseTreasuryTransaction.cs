using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Warehouse.Treasury;

public class WarehouseTreasuryTransaction : EntityBase<int>
{
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
    public int WarehouseTreasuryId { get; set; }
    
    public int WarehouseId { get; set; }
    
    public int InvoiceId { get; set; }
    
    public decimal Amount { get; set; }
    
    public decimal LastBalance { get; set; }

    public TransactionType TreasuryTransactionType { get; set; }
    
    public TreasuryTransactionFrom TreasuryTransactionFrom { get; set; }
    
    public Invoice.Invoice? Invoice { get; set; }
    public Warehouse? Warehouse { get; set; }
    public WarehouseTreasury? WarehouseTreasury { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
}