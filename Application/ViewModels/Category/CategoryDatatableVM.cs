using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Invoices;

public class CategoryDatatableVM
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
    public string picture { get; set; }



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
