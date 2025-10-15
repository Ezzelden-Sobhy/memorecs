using Domain.Models.Base;

namespace Domain.Models.Warehouse.Treasury;

public class WarehouseTreasury : EntityBase<int>
{
    public int WarehouseId { get; set; }
    
    
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
    
    public decimal Balance { get; set; }
    
    public decimal LastBalance { get; set; }
    
    public Warehouse? Warehouse { get; set; }
    
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
    
    public ICollection<WarehouseTreasuryTransaction>? WarehouseTreasuryTransactions { get; set; }
    

}