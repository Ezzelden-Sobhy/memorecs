using Domain.Models.Constants;

namespace Application.ViewModels.Invoices
{
    public class DeductTransactionVM
    {
        public int InvoiceId { get; set; }
        public int WarehouseId { get; set; }
        public InvoiceStatus Status { get; set; }
        public InvoicePayType PayType { get; set; }
        public decimal AmounToDeduct { get; set; }
        public string CreatedBy { get; set; }
        public string? Note { get; set; }
    }
}
