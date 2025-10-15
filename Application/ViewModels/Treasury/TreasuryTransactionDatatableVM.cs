using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Treasury;

public class TreasuryTransactionDatatableVM
{
    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }

    [SearchableString]
    [Sortable]
    public string CreatedBy { get; set; }

    [SearchableString]
    [Sortable]
    public string UpdatedBy { get; set; }

    public int? InvoiceId { get; set; }


    public decimal Amount { get; set; }

    public decimal LastBalance { get; set; }
    public string? Note { get; set; }

    public EnumKeyValueVM TreasuryTransactionType { get; set; }

    public EnumKeyValueVM TreasuryTransactionFrom { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime UpdatedOnUtc { get; set; }
}
