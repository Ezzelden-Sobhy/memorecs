namespace Application.ViewModels.Invoices;

public class ConfirmStrategyVM : ConfirmInvoiceVM
{
    public string? CurrentId { get; set; }
    public Domain.Models.Invoice.Invoice Invoice { get; set; }

}
