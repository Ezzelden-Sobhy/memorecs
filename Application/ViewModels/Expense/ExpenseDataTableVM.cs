using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ViewModels.Expense
{
    public class ExpenseDataTableVM
    {
        [SearchableInt]
        [Sortable(Default = false)]
        public int Id { get; set; }


        [SearchableString]
        [Sortable]
        public string Sales { get; set; }

        [SearchableString]
        [Sortable]
        public decimal Amount { get; set; }

        [SearchableString]
        [Sortable]
        public string Reason { get; set; }
        [SearchableString]
        [Sortable]
        public EnumKeyValueVM TransactionType { get; set; }
        [SearchableString]
        [Sortable]
        public EnumKeyValueVM Status { get; set; }
   

        [SearchableString]
        [Sortable]
        public bool Hidden { get; set; }


        [SearchableInt]
        [Sortable]
        public int displayorder { get; set; }


        [SearchableString]
        [Sortable]
        public string CreatedByName { get; set; }

        [SearchableString]
        [Sortable]
        public string UpdatedByName { get; set; }

        [SearchableDateTime]
        [Sortable]
        public string CreatedOnUtc { get; set; }

        [SearchableDateTime]
        [Sortable]
        public string UpdatedOnUtc { get; set; }
    }
}
