using System.ComponentModel.DataAnnotations;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using Microsoft.AspNetCore.Identity;

namespace Domain.Models;

public class UserTableViewModel
{

    [SearchableString]
    [Sortable(Default = false)]
    public string Id { get; set; }

    [IncludeInReport(Order = 1)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Full Name")]
    public string? FullName { get; set; }

    [IncludeInReport(Order = 2)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [IncludeInReport(Order = 3)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Mobile")]
    public string? Mobile { get; set; }


    [SearchableEnum(typeof(Gender))]
    [IncludeInReport(Order = 4)]
    [Sortable]
    [Display(Name = "Gender")]
    public string? Gender { get; set; }

    [IncludeInReport(Order = 6)]
    [Searchable]
    [Sortable]
    [Display(Name = "Picture")]
    public string? Picture { get; set; }

    [IncludeInReport(Order = 7)]
    [Searchable]
    [Sortable]
    [Display(Name = "BirthDay")]
    public string? BirthDay { get; set; }  
        

    [IncludeInReport(Order = 8)]
    [Searchable]
    [Sortable]
    [Display(Name = "Active")]
    public bool Active { get; set; }
    
    
    [IncludeInReport(Order = 9)]
    [Searchable]
    [Sortable]
    [Display(Name = "Roles")]
    public ICollection<string>? Roles { get; set; }


}