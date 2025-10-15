using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.StakeHolderTransaction;

public class StakeholderTransactionDatatable
{
    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }

    [SearchableString]
    [Sortable]
    public decimal Amount { get; set; }

    [SearchableString]
    [Sortable]
    public string? Reason { get; set; }

    [SearchableString]
    [Sortable]
    public string? UpdatedBy { get; set; }

    public EnumKeyValueVM Transactiontype { get; set; }
    public EnumKeyValueVM Status { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }

    [SearchableDateTime]
    [Sortable]
    public DateTime UpdatedOnUtc { get; set; }
}
