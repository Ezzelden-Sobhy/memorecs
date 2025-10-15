using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using Domain.Models.Constants;

namespace Application.ViewModels.Record;

public class RecordVM : EntityBase<int>
{
    public string? OwnerById { get; set; }
    public string? CreatedById { get; set; }
    
    public string? UpdatedById { get; set; }
    
    public string? CreatedByName { get; set; }
    
    public string? UpdatedByName { get; set; }
    
    [DefaultValue(false)]
    public bool Used { get; set; }
    public bool Printed { get; set; }
    
    public string? Title { get; set; }
    
    [Display(Name = "Record Duration")]
    public int RecordDuration { get; set; }
    
    [Display(Name = "Record Link")]
    public string? RecordLink { get; set; }
    
    [Display(Name = "Record Link")]
    public string? RecordSRC { get; set; }
    
    [Required(ErrorMessage = "The {0} is required")]
    [Display(Name = "Record Token")]
    public string? RecordToken { get; set; }
    
    public bool RecordExist { get; set; }
    public RecordType RecordType { get; set; }
    
    [DefaultValue(false)]
    public bool Damaged { get; set; }
    
    
    [DefaultValue(false)]
    public bool Master { get; set; }
    
    public long RecordVisit { get; set; }
    
    public string? RecordURLLink { get; set; }
    public string? InvoiceNumber { get; set; }
    public int? InvoiceItemId { get; set; }
    public bool HasImages { get; set; }
    public int ImagesCount { get; set; }
    public bool HasVideos { get; set; }
    public int VideosCount { get; set; }
    
    public bool HasLink { get; set; }
    
    public bool HasNotes { get; set; }
    
    public int NoteCount { get; set; }
    
    public int? InvoiceItemWithRecordId { get; set; }
    
    public int ProductId { get; set; }
    
    public bool PublishVideo { get; set; }
    public bool PublishImage { get; set; }
    public bool PublishVoice { get; set; }
    public bool PublishLink { get; set; }
    public DateTime? OwnerByOnDate { get; set; }
    
    public RecordSettingVM? RecordSetting { get; set; }
    
    public DateTime? ExpirationDate { get; set; }

    public bool AllowToEdit { get; set; }


}