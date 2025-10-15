using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Warehouse
{
    public class WareHouseTransDataTableVM
    {
        [SearchableInt]
        [Sortable(Default = false)]
        public int Id { get; set; }

        [SearchableString]
        [Sortable]
        public decimal Amount { get; set; }


        [SearchableString]
        [Sortable]
        public string LastBalance { get; set; }
        [SearchableString]
        [Sortable]
        public EnumKeyValueVM TransactionType { get; set; }

        [SearchableString]
        [Sortable]
        public EnumKeyValueVM TransactionFrom { get; set; }



        [SearchableString]
        [Sortable]
        public string CreatedByName { get; set; }


        [SearchableDateTime]
        [Sortable]
        public DateTime CreatedOnUtc { get; set; }

    }
}
