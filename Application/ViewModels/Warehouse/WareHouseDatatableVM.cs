using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Warehouse;

public class WareHouseDatatableVM
{
    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }


    [SearchableString]
    [Sortable]
    public string AssignProduct { get; set; }

    [SearchableString]
    [Sortable]
    public string City { get; set; }

    [SearchableString]
    [Sortable]
    public string Name { get; set; } 
    [SearchableString]
    [Sortable]
    public string Address { get; set; } 
    [SearchableString]
    [Sortable]
    public string Location { get; set; }  
    [SearchableString]
    [Sortable]
    public int Quantity { get; set; }   
    [SearchableString]
    [Sortable]
    public int Available { get; set; }  
    [SearchableString]
    [Sortable]
    public int Reserved { get; set; } 
    [SearchableString]
    [Sortable]
    public int Sold { get; set; } 
    [SearchableString]
    [Sortable]
    public int Damaged { get; set; } 
    [SearchableString]
    [Sortable]
    public int Orders { get; set; }
    [SearchableString]
    [Sortable]
    public int Requests { get; set; } 
    [SearchableString]
    [Sortable]
    public int ApprovedRequests { get; set; }
    [SearchableString]
    [Sortable]
    public int CanceledRequests { get; set; }
    public int PendingRequests { get; set; }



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
