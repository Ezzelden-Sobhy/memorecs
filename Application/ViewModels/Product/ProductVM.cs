using System.ComponentModel.DataAnnotations;
using Domain.Models;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels.Product;

public class ProductVM : EntityBase<int>, ILocalizedName , ILocalizedDescription
{
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Category")]
    public int? CategoryId { get; set; }
    [Display(Name = "Category")]
    public string? CategoryName { get; set; }
    

    [Display(Name = "Template")]
    [RequiredIf("UseTemplate == true",ErrorMessage = "The {0} is required")]
    public int? TemplateId { get; set; }
    
    [Display(Name = "Template")]
    public string? TemplateName { get; set; }
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
    
    [Display(Name = "English Name")]
    [Required(ErrorMessage ="The {0} is required")]
    public string EnName { get; set; }
    
    [Display(Name = "Arabic Name")]
    [Required(ErrorMessage ="The {0} is required")]
    public string ArName { get; set; }
    
    [Display(Name = "English Description")]
    [UIHint("Textarea")]
    public string? EnDescription { get; set; }
    
    [Display(Name = "Arabic Description")]
    [UIHint("Textarea")]
    public string? ArDescription { get; set; }    
    
    [Display(Name = "Picture")]
    [UIHint("PicUploader")]
    public string? Picture { get; set; }
    
    
    [Display(Name = "Design Template PDF")]
    [UIHint("FileUploader")]
    public string? DesignTemplatePDF { get; set; } 

    
    [Display(Name = "Group Prices")]
    public int GroupPrices { get; set; }
    
    [Display(Name = "Quantity")]
    public int Quantity { get; set; }
    
    [Display(Name = "Available")]
    public int Available { get; set; }
    
    [Display(Name = "Damaged")]
    public int Damaged { get; set; }
    
    [Display(Name = "Reserved")]
    public int Reserved { get; set; }
    
    
    [Display(Name = "Sold")]
    public int Sold { get; set; }
    
    [Display(Name = "Use Template")]
    public bool UseTemplate { get; set; } 


}