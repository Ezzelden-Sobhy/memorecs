using Domain.Models.Base;
using Domain.Models.Invoice;

namespace Domain.Models.Record;

public class InvoiceItemWithRecord : EntityBase<int>
{

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    public int InvoiceItemId { get; set; }

    public int? RecordId { get; set; }

    public InvoiceItem? InvoiceItem { get; set; }
    public Record? Record { get; set; }
}