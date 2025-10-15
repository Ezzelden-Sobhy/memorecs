using System.ComponentModel;
using Domain.Models.Base;
using Domain.Models.Constants;
using Domain.Models.ManageUser;

namespace Domain.Models.Record;

public class Record : EntityBase<int>
{
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    public string? OwnerById { get; set; }
    public int WarehouseProductGenerateQRCodeRequestId { get; set; }
    
    public bool Used { get; set; }
    public bool Damaged { get; set; }
    
    public bool Printed { get; set; }
    
    public string? Title { get; set; }
    public int? RecordDuration { get; set; }
    public string? RecordLink { get; set; }
    public string? RecordToken { get; set; }
    public string? RecordSRC { get; set; }
    
    [DefaultValue(0)]
    public long RecordVisit { get; set; }
    
    public RecordType RecordType { get; set; }
    
    public string? RecordURLLink { get; set; }
    
    public WarehouseProductGenerateQRCodeRequest.WarehouseProductGenerateQRCodeRequest? WarehouseProductGenerateQRCodeRequest { get; set; }
    public ApplicationUser? CreatedBy { get; set; }
    public ApplicationUser? UpdatedBy { get; set; }
    public ApplicationUser? OwnerBy { get; set; }
    public DateTime? OwnerByOnDate { get; set; }
    public InvoiceItemWithRecord? InvoiceItemWithRecord { get; set; }
    public UserQrCode? UserQrCode { get; set; }
    public RecordSetting? RecordSetting { get; set; }
    
    
    public ICollection<RecordPicture>? RelatedPicture { get; set; }
    public ICollection<RecordVideo>? RecordVideo { get; set; }

    public bool PublishVideo { get; set; }
    public bool PublishImage { get; set; }
    public bool PublishVoice { get; set; }
    public bool PublishLink { get; set; }
    public DateTime? ExpirationDate { get; set; }
    
    

}



