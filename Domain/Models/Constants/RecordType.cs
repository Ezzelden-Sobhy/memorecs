using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum RecordType
{
    [Display(Name = "Voice")]
    Voice,
    [Display(Name = "Video")]
    Video,
    [Display(Name = "Image")]
    Image,
    [Display(Name = "URL")]
    URL,
    [Display(Name = "Note")]
    Note,
}
