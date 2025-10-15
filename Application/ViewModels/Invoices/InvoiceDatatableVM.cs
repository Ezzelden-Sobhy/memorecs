using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Invoices;

public class InvoiceDatatableVM
{
    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }


    [SearchableString]
    [Sortable]
    public string InvoiceNumber { get; set; }

    [SearchableString]
    [Sortable]
    public string PartnerName { get; set; }

    [SearchableString]
    [Sortable]
    public string WarehouseName { get; set; }

    [SearchableString]
    [Sortable]
    public string DeliveryDate { get; set; }
    public int InvoiceStatusValue { get; set; }

    [SearchableString]
    [Sortable]
    public string InvoiceStatusName { get; set; }

    public int InvoiceStepValue { get; set; }
    [SearchableString]
    [Sortable]
    public string InvoiceStepName { get; set; }

    public int InvoicePayTypeValue { get; set; }
    [SearchableString]
    [Sortable]
    public string InvoicePayTypeName { get; set; }
    [SearchableString]
    [Sortable]
    public decimal SubTotal { get; set; }

    [SearchableString]
    [Sortable]
    public decimal Discount { get; set; }
    [SearchableString]
    [Sortable]
    public decimal Total { get; set; }

    [SearchableString]
    [Sortable]
    public string ReferenceInvoiceNumber { get; set; }


    [SearchableInt]
    [Sortable]
    public int ItemsCount { get; set; }


    [SearchableString]
    [Sortable]
    public string CreatedByName { get; set; }

    [SearchableString]
    [Sortable]
    public string UpdatedByName { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime UpdatedOnUtc { get; set; }

    [SearchableString]
    [Sortable]
    public decimal RemainingAmount { get; set; }

    [SearchableString]
    [Sortable]
    public decimal PaidAmount { get; set; }

}
