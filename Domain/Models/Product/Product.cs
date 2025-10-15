using System.ComponentModel;
using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Domain.Models.Warehouse.WarehouseItem;

namespace Domain.Models.Product;

public class Product : EntityBase<int> , ILocalizedName , ILocalizedDescription
{
    
    public int? TemplateId { get; set; }
    public int? CategoryId { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    public string? EnName { get; set; }
    
    public string? ArName { get; set; }
    
    public string? EnDescription { get; set; }
    
    public string? ArDescription { get; set; }    
    
    public string? Picture { get; set; }
    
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
    
    public bool UseTemplate { get; set; } 
    public string? DesignTemplatePDF { get; set; } 

    
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }
    public  ICollection<ProductPrice.ProductPrice>? ProductPrices { get; set; }
    public  ICollection<WarehouseItem>? WarehouseItems { get; set; }
    
    public  Category.Category? Category { get; set; }
    public  Template.Template? Template { get; set; }
    
    public  ProductSetting? ProductSetting { get; set; }
    
    
    

}