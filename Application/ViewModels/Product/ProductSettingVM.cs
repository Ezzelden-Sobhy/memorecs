using System.ComponentModel.DataAnnotations;
using Domain.Models.Constants;

namespace Application.ViewModels.Product;

public class ProductSettingVM
{
    public int? Id { get; set; }
    public int ProductId { get; set; }
    public int ImageCount { get; set; }
    public int VideoCount { get; set; }
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }

    [Display(Name = "Time Limit")]
    [Range(1, int.MaxValue, ErrorMessage = "The {0} must be at least {1}")]
    public int TimeLimit { get; set; } = 1;
    
    [Display(Name = "Record Edit Limitation Type")]
    public RecordEditLimitationType RecordEditLimitationType { get; set; }
    
    [Display(Name = "Edit Count")]
    public int EditCount { get; set; }
    
    [Display(Name = "Edit Expiration Days")]
    public int EditExpirationDays { get; set; }
    
    
    public QrCodeRecordPolicy Policy { get; set; }
    public List<RecordType>? RecordTypes { get; set; }
}