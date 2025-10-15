using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Product
{
    public class ProductDataTableVM
    {
        [SearchableInt]
        [Sortable(Default = false)]
        public int Id { get; set; }


        [SearchableString]
        [Sortable]
        public string EnglishName { get; set; }

        [SearchableString]
        [Sortable]
        public string ArabicName { get; set; }

        [SearchableString]
        [Sortable]
        public string Category { get; set; }

        [SearchableString]
        [Sortable]
        public string picture { get; set; }
        
        [SearchableString]
        [Sortable]
        public string DesignTemplatePDF { get; set; }
        public bool Template { get; set; }

        [SearchableString]
        [Sortable]
        public string GroupPrices { get; set; }

        public int Quantity { get; set; }
    

        public int Available { get; set; }
        public int Reserved { get; set; }
        public int Sold { get; set; }
        public int Damaged { get; set; }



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
