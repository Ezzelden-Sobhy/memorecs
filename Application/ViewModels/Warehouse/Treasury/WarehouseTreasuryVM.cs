using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;

namespace Application.ViewModels.Warehouse.Treasury;

public class WarehouseTreasuryVM : EntityBase<int>
{
    [Display(Name = "Warehouse")]
    public int WarehouseId { get; set; }

    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    [DefaultValue(0)]
    public decimal Balance { get; set; }
    
    [DefaultValue(0)]
    [Display(Name = "Last Balance")]
    public decimal LastBalance { get; set; }
}