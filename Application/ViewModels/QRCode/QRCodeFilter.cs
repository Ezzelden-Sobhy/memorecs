
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.QRCode;

public class QRCodeFilter
{
    [Display(Name = "Invoice Id")]
    public int? InvoiceId { get; set; }
    
    [Display(Name = "Invoice Item Id")]
    public int? InvoiceItemId { get; set; }
    
    [Display(Name = "Invoice Item With Record Id")]
    public int? InvoiceItemWithRecordId { get; set; }
    
    [Display(Name = "Record Link")]
    public string? RecordLink { get; set; }
    
    
    [Display(Name = "Code")]
    public string? Code { get; set; }
}