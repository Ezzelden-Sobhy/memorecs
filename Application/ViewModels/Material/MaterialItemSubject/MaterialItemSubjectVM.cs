using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Domain.Models.Base;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Application.ViewModels.Material.MaterialItemSubject;

public class MaterialItemSubjectVM : EntityBase<int>
{
    public int MaterialItemId { get; set; }
    
    [Display(Name = "Language")]
    public int LanguageId { get; set; }
    
    [Display(Name = "Language")]
    public string? LanguageName { get; set; }
    
    [Display(Name = "Audio")]
    [RequiredIf("Audio == true", ErrorMessage = "The {0} is required")]
    [UIHint("FileUploader")]
    public string? AudioSRC { get; set; }

    [Display(Name = "Video")]
    [RequiredIf("Video == true", ErrorMessage = "The {0} is required")]
    [UIHint("FileUploader")]
    public string? VideoSRC { get; set; }
    
    [DefaultValue(false)]
    public bool Audio { get; set; }
    
    [DefaultValue(false)]
    public bool Video { get; set; }
    
    
    public string? CreatedById { get; set; }
    public string? UpdatedById { get; set; }
    
    [Display(Name = "Created By")]
    public string? CreatedByName { get; set; }
    [Display(Name = "Updated By")]
    public string? UpdatedByName { get; set; }
}