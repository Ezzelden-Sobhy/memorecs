using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum Roles
{
    [Display(Name = "Admin")]
    Admin = 1,
    [Display(Name = "Manage Warehouses")]
    ManageWarehouses,
    [Display(Name = "Manage Invoices")]
    ManageInvoices,
    [Display(Name = "Web Editor")]
    WebEditor,
    [Display(Name = "Sales")]
    Sales,
    [Display(Name = "Stakeholder")]
    Stakeholder,
    [Display(Name = "Distributor")]
    Distributor

}
