namespace Application.ViewModels.Invoices
{
    public class InvoiceItemForUpdateQuantities
    {
        public int WarehouseItemId { get; set; }
        public int InvoiceItemId { get; set; }
        public IEnumerable<Domain.Models.Record.InvoiceItemWithRecord> InvoiceItemWithRecords { get; set; }
        public int ReturnedQty { get; set; }
        public int DamagedQty { get; set; }
    }
}
