using Domain.Models.Base;
using System.ComponentModel;

namespace Domain.Models.Warehouse.WarehouseItem;

public class WarehouseItem : EntityBase<int>
{
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }


    [DefaultValue(0)]
    public int Quantity { get; set; }
    [DefaultValue(0)]
    public int Available { get; set; }
    [DefaultValue(0)]
    public int Damaged { get; set; }
    [DefaultValue(0)]
    public int Reserved { get; set; }
    [DefaultValue(0)]
    public int Sold { get; set; }
    [DefaultValue(0)]
    public int Orders { get; set; }

    [DefaultValue(0)]
    public int Requests { get; set; }

    [DefaultValue(0)]
    public int ApprovedRequests { get; set; }

    [DefaultValue(0)]
    public int PendingRequests { get; set; }

    [DefaultValue(0)]
    public int CanceledRequests { get; set; }

    [DefaultValue(false)]
    public bool NotAvailable { get; set; }


    public string? Message { get; set; }

    public ApplicationUser? CreatedBy { get; set; }

    public ApplicationUser? UpdatedBy { get; set; }
    public Product.Product? Product { get; set; }
    public Warehouse? Warehouse { get; set; }
    public ICollection<WarehouseProductGenerateQRCodeRequest.WarehouseProductGenerateQRCodeRequest>? WarehouseProductGenerateQRCodeRequests { get; set; }
}