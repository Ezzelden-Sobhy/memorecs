using Domain.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels;

public class ProductPriceVM : EntityBase<int>
{
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Product")]
    public int ProductId { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }

    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Name")]
    public string Name { get; set; }

    [Required(ErrorMessage = "The {0} is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    [Display(Name = "Price")]
    public decimal Price { get; set; }

    [Display(Name = "Message")]
    [UIHint("Textarea")]
    public string? Message { get; set; }


}