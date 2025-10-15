using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Warehouse.WarehouseItem;

public class WarehouseItemDatatable
{
    public int Id { get; set; }

    [Display(Name = "Product")]
    [Required(ErrorMessage = "The {0} is required")]
    public int ProductId { get; set; }

    [Display(Name = "Product")]
    public string? ProductName { get; set; }

    [Display(Name = "Picture")]
    public string? ProductPicture { get; set; }

    [Display(Name = "Warehouse")]
    [Required(ErrorMessage = "The {0} is required")]
    public int WarehouseId { get; set; }

    [DefaultValue(0)]
    public int Quantity { get; set; }

    [DefaultValue(0)]
    public int Available { get; set; }

    [DefaultValue(0)]
    public int Damaged { get; set; }
    [DefaultValue(0)]
    public int Reserved { get; set; }
    [DefaultValue(0)]
    public int Sold { get; set; }
    [DefaultValue(0)]
    public int Orders { get; set; }

    [UIHint("Textarea")]
    public string? Message { get; set; }

    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }

    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
}
