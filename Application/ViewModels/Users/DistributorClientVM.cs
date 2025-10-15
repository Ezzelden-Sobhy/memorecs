using System.ComponentModel.DataAnnotations;
using Domain.Models.Constants;
using Domain.Models.Expenses;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;

namespace Application.ViewModels.Users;

public class DistributorClientVM
{
    public int Id { get; set; }
    
    public int DistributorId { get; set; }
    
    public QrCodeRecordPolicy? Policy { get; set; }
    
    public List<RecordType>? RecordTypes { get; set; }

    public int RecordLimit { get; set; }
    
    public string? ReferenceNumber { get; set; }
    
    public Status  Status { get; set; }
    
}


public class DistributorClientViewModel
{
    [SearchableString]
    [Sortable(Default = false)]
    public int Id { get; set; }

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
    [Display(Name = "Record Limit")]
    public int? RecordLimit { get; set; }
    
    [IncludeInReport(Order = 5)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Policy")]
    public string? Policy { get; set; }
    
    
    [IncludeInReport(Order = 6)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Types")]
    public string? Types { get; set; }

    
    [IncludeInReport(Order = 7)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Reference Number")]
    public string ReferenceNumber { get; set; }
    
    [IncludeInReport(Order = 8)]
    [SearchableString]
    [Sortable]
    [Display(Name = "Status")]
    public Status Status { get; set; }
    
}