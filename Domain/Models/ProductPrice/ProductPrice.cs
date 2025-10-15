using Domain.Models.Base;
using Domain.Models.Invoice;

namespace Domain.Models.ProductPrice;

public class ProductPrice : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public int ProductId { get; set; }
    
    public string? Name { get; set; }
    
    public decimal? Price { get; set; }
    
    public string? Message { get; set; }

    public Product.Product? Product { get; set; }
    public ICollection<InvoiceItem>? InvoiceItems { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }

}