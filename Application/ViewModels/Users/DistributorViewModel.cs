using System.ComponentModel.DataAnnotations;
using Domain.Models.Constants;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Users;

public class DistributorViewModel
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
    
    
    [IncludeInReport(Order = 4)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Logo")]
    public string? Logo { get; set; }
    
    [IncludeInReport(Order = 5)]
    [SearchableString]
    [Sortable]
    [Display(Name = "MinRecordPerCustomer")]
    public int? MinRecordPerCustomer { get; set; }
    
    
    [IncludeInReport(Order = 6)]
    [SearchableString]
    [Sortable]
    [Display(Name = "MaxRecordPerCustomer")]
    public int? MaxRecordPerCustomer { get; set; }
    
    [IncludeInReport(Order = 7)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Policy")]
    public string? Policy { get; set; }
    
    
    [IncludeInReport(Order = 8)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Types")]
    public string? Types { get; set; }

    
    [IncludeInReport(Order = 9)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Active")]
    public bool Active { get; set; }
    
}