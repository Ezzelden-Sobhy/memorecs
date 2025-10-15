using System.ComponentModel.DataAnnotations;
using Spark.Domain.Services;

namespace Application.ViewModels.Record;

public class RecordLinkVm
{
    [Display(Name = "Link URL")]
    [Required(ErrorMessage = "Link URL is required")]
    [SafeHtmlContent]
    [UIHint("Textarea")]
    [Url(ErrorMessage = "Invalid URL")]
    [RegularExpression(
        @"^(?:https?:\/\/(?:www\.)?)?" +
        @"(?:facebook\.com" +
        @"|twitter\.com" +
        @"|x\.com" +
        @"|youtu\.be" +
        @"|(?:music\.)?youtube\.com" +
        @"|instagram\.com" +
        @"|(?:(?:play|open)\.)?spotify\.com" +
        @"|(?:(?:play|open)\.)?anghami\.com" +
        @"|soundcloud\.com)\/.*$",
        ErrorMessage = "VoiceLinkError"
    )]
    
    public string LinkURL { get; set; }
}