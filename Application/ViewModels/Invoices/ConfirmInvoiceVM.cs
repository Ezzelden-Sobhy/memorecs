using Domain.Models.Constants;

namespace Application.ViewModels.Invoices;

public class ConfirmInvoiceVM
{
    public int Id { get; set; }
    public IEnumerable<ModifiedInvoiceExcelVM>? UpdatedQuantities { get; set; }
}
public class ModifiedInvoiceExcelVM
{
    public int Id { get; set; }
    public int WarehouseItemId { get; set; }
    public InvoiceItemStatus InvoiceItemStatus { get; set; }
}

