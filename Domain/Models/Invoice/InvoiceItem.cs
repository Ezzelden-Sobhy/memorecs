using Domain.Models.Base;
using Domain.Models.Record;
using Domain.Models.Warehouse.WarehouseItem;
using System.ComponentModel;

namespace Domain.Models.Invoice;

public class InvoiceItem : EntityBase<int>
{
    public string? CreatedById { get; set; }

    public string? UpdatedById { get; set; }

    public int WarehouseItemId { get; set; }


    public int InvoiceId { get; set; }

    public int ProductPriceId { get; set; }

    public string? ProductName { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    [DefaultValue(0)]
    public int Accepted { get; set; }

    [DefaultValue(0)]
    public int Damaged { get; set; }

    public int Available { get; set; }

    public decimal TotalPrice { get; set; }

    public ApplicationUser? CreatedBy { get; set; }

    public ApplicationUser? UpdatedBy { get; set; }

    public WarehouseItem? WarehouseItem { get; set; }

    public ProductPrice.ProductPrice? ProductPrice { get; set; }
    public Invoice? Invoice { get; set; }
    public ICollection<InvoiceItemWithRecord>? InvoiceItemWithRecords { get; set; }
}