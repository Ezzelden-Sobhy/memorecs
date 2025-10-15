using Domain.Models.Base;
using Domain.Models.Constants;

namespace Domain.Models.Product;

public class ProductSetting : EntityBase<int>
{

    public int ProductId { get; set; }
 

    public int ImageCount { get; set; }
    
    public int VideoCount { get; set; }
    
    public int TimeLimit { get; set; }
    
    public RecordEditLimitationType RecordEditLimitationType { get; set; }
    public int EditCount { get; set; }
    public int EditExpirationDays { get; set; }
    
    public QrCodeRecordPolicy Policy { get; set; }
    
    public List<RecordType>? RecordTypes { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    public  Product? Product { get; set; }
    
    
    public ApplicationUser? CreatedBy { get; set; }
    
    public  ApplicationUser? UpdatedBy { get; set; }

}