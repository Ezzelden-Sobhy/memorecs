
using Domain.Models.Base;
using Domain.Models.Constants;
using Domain.Models.InvoiceTransactions;

namespace Domain.Models.Invoice;

public class Invoice : EntityBase<int>
{

    public int? ReferenceInvoiceId { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    public int WarehouseId { get; set; }

    public int PartnerId { get; set; }


    public string? InvoiceNumber { get; set; }


    public DateTime DeliveryDate { get; set; }

    public ICollection<InvoiceItem>? Items { get; set; }

    public string? ReasonForReturn { get; set; }


    public decimal SubTotal { get; set; }

    public decimal Discount { get; set; }

    public decimal RemainingAmount { get; set; }
    public decimal PaidAmount { get; set; }

    public decimal Total { get; set; }

    public string? Note { get; set; }
    public string? ItemsExcelModifications { get; set; }
    public bool Closed { get; set; }

    public bool Master { get; set; }

    public InvoiceStatus InvoiceStatus { get; set; }
    public InvoiceStep InvoiceStep { get; set; }
    public InvoicePayType InvoicePayType { get; set; }


    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
    public Partner.Partner? Partner { get; set; }
    public Warehouse.Warehouse? Warehouse { get; set; }
    public Invoice? ReferenceInvoice { get; set; }
    public ICollection<InvoiceTransaction>? InvoiceTransactions { get; set; }



    public void CalculatePrice()
    {
        if (this is { Items: not null } && this.Items.Any())
        {
            var total = 0m;

            if (this.InvoiceStatus == InvoiceStatus.RequestToSell || this.InvoiceStatus == InvoiceStatus.ReturnDamaged || this.InvoiceStatus == InvoiceStatus.ReturnUnwanted || this.InvoiceStatus == InvoiceStatus.ReturnPartiallyDamaged)
            {
                this.SubTotal = 0;
                this.SubTotal = this.Items.Select(e => e.TotalPrice).Sum();
                total = this.SubTotal - this.Discount;
                this.Total = total > 0 ? total : 0;
            }


            if (this.InvoiceStatus == InvoiceStatus.ReturnPartiallyAccepted || this.InvoiceStatus == InvoiceStatus.ReturnPartiallyDamagedAndAccepted)
            {
                this.SubTotal = this.Items.Select(e => e.UnitPrice * e.Available).Sum();
                total = this.SubTotal - this.Discount;
                this.Total = total > 0 ? total : 0;
            }

        }
    }
}




