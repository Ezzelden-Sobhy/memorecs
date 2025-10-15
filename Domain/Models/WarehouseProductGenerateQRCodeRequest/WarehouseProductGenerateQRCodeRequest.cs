using Domain.Models.Base;
using Domain.Models.Constants;
using Domain.Models.Warehouse.WarehouseItem;

namespace Domain.Models.WarehouseProductGenerateQRCodeRequest;

public class WarehouseProductGenerateQRCodeRequest : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    public int WarehouseItemId { get; set; }
    
    public int WarehouseId { get; set; }
    
    public int Quantity { get; set; }
    
    public string? Message { get; set; }
    
    public int? TimeLimit { get; set; }

    
    public RequestStatus RequestStatus { get; set; }
    
    public WarehouseItem? WarehouseItem { get; set; }
    
    public Warehouse.Warehouse? Warehouse { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
    public ICollection<Record.Record>? Records { get; set; }
}

