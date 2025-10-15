using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.LoginsHistory;

public class LoginHistoryDatatable
{

    [SearchableInt]
    [Sortable(Default = false)]
    public int Id { get; set; }


    [SearchableString]
    [Sortable]
    [Display(Name = "Message")]
    public string? Message { get; set; }

    [SearchableString]
    [Sortable]
    [Display(Name = "IpAddress")]
    public string? IpAddress { get; set; }


    [SearchableString]
    [Sortable]
    [Display(Name = "Status")]
    public string Status { get; set; }

    [SearchableString]
    [Display(Name = "Full Name")]
    [Sortable]
    public string? FullName { get; set; }

    [SearchableString]
    [Display(Name = "Email")]
    [Sortable]
    public string? Email { get; set; }


    [Display(Name = "Created Date")]
    [SearchableDateTime]
    [Sortable]
    public DateTime CreatedOnUtc { get; set; }
}
