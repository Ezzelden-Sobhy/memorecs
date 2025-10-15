using Domain.Models.Base;
using Domain.Models.Base.Extentions.Localization;
using Fingers10.ExcelExport.Attributes;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Attributes;
using Microsoft.AspNetCore.Mvc.Formatters;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using UoN.ExpressiveAnnotations.NetCore.Attributes;

namespace Domain.Models;

public class HomeBanner : EntityBase<int>, ILocalizedName
{
    public int? EventId { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }

    [Display(Name = "Arabic Description")]
    [UIHint("Editor")]
    public string? ArDescription { get; set; }

    [Display(Name = "English Description")]
    [UIHint("Editor")]
    public string? EnDescription { get; set; }

    [Display(Name = "Arabic Link")]
    public string? ArLink { get; set; }

    [Display(Name = "English Link")]
    public string? EnLink { get; set; }


    [Display(Name = "Link Target")]
    public LinkTarget LinkTarget { get; set; }

    [Display(Name = "Banner Type")]
    public BannerType BannerType { get; set; }

    [Display(Name = "Show Target")]
    public ShowType ShowType { get; set; }

}

public enum LinkTarget
{
    _self = 1,
    _blank
}
public enum ShowType
{
    [Display(Name = "All")]
    All = 1,
    [Display(Name = "Mobile")]
    Mobile,
    [Display(Name = "Web")]
    Web
}

public enum BannerType
{
    [Display(Name = "Default")]
    Default = 1,
    [Display(Name = "Event")]
    Event
}




public class HomeBannerVM
{
    [Display(Name = "Id")]
    public int Id { get; set; }

    public int BannerId { get; set; }

    [Display(Name = "Event")]
    [RequiredIf("BannerType == 2", ErrorMessage = "{0} is required")]
    public int? EventId { get; set; }


    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "Arabic Name")]
    public string ArName { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [MaxLength(255, ErrorMessage = "Maximum characters is 255 character")]
    [Display(Name = "English Name")]
    public string EnName { get; set; }

    [Display(Name = "Arabic Description")]
    [UIHint("Editor")]
    public string? ArDescription { get; set; }

    [Display(Name = "English Description")]
    [UIHint("Editor")]
    public string? EnDescription { get; set; }


    [Display(Name = "Arabic Link")]
    public string? ArLink { get; set; }

    [Display(Name = "English Link")]
    public string? EnLink { get; set; }


    [Display(Name = "Link Target")]
    public LinkTarget LinkTarget { get; set; }


    [Display(Name = "Media Type")]
    public MediaType MediaType { get; set; }

    [Display(Name = "Show Target")]
    public ShowType ShowType { get; set; }

    [Display(Name = "Banner Type")]
    public BannerType BannerType { get; set; }

    [UIHint("PicUploader")]
    [Display(Name = "Arabic Web Image 1920x700")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? ArImageWebUrl { get; set; }


    [UIHint("PicUploader")]
    [Display(Name = "English Web Image 1920x700")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? EnImageWebUrl { get; set; }

    [UIHint("PicUploader")]
    [Display(Name = "Arabic Web Small Image 750x750")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? ArImageWebSmallUrl { get; set; }


    [UIHint("PicUploader")]
    [Display(Name = "English Web Small Image 750x750")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? EnImageWebSmallUrl { get; set; }

    [UIHint("PicUploader")]
    [Display(Name = "Arabic Mobile Image 750x750")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? ArImageMobileUrl { get; set; }


    [UIHint("PicUploader")]
    [Display(Name = "English Mobile Image 750x750")]
    [RequiredIf("MediaType == 1", ErrorMessage = "{0} is required")]
    public string? EnImageMobileUrl { get; set; }


    [UIHint("PicUploader")]
    [Display(Name = "Video Picture 1920x700")]
    [RequiredIf("MediaType == 2", ErrorMessage = "{0} is required")]
    public string? VideoPicture { get; set; }


    [UIHint("PicUploader")]
    [Display(Name = "Video Picture Small 750x750")]
    [RequiredIf("MediaType == 2", ErrorMessage = "{0} is required")]
    public string? VideoPictureSmall { get; set; }



    [Display(Name = "Video Link")]
    [RequiredIf("MediaType == 2", ErrorMessage = "{0} is required")]
    [UIHint("Video")]
    public string? VideoLink { get; set; }


    [Display(Name = "File Link")]
    [RequiredIf("MediaType == 3", ErrorMessage = "{0} is required please upload GIF File")]
    [UIHint("FileUploader")]
    public string? FileLink { get; set; }

    [ScaffoldColumn(false)]
    [Required(ErrorMessage = "*")]
    [DefaultValue(false)]
    public bool Deleted { get; set; }

    [Display(Name = "Created On Utc")]
    public DateTime CreatedOnUtc { get; set; } = Extantion.AddUtcTime();

    [Display(Name = "Updated On Utc")]
    public DateTime UpdatedOnUtc { get; set; } = Extantion.AddUtcTime();

    [Display(Name = "Display Order")]
    [DefaultValue(10)]
    public int? DisplayOrder { get; set; }

    [Display(Name = "Hidden")]
    [Required(ErrorMessage = "*")]
    [DefaultValue(false)]
    public bool Hidden { get; set; }
}

public class HomeBannerDataTable
{
    [Display(Name = "Id")]
    [IncludeInReport(Order = 1)]
    public int Id { get; set; }

    [IncludeInReport(Order = 2)]
    [SearchableString()]
    public string? ArName { get; set; }

    [IncludeInReport(Order = 3)]
    [SearchableString]
    public string? EnName { get; set; }

    [IncludeInReport(Order = 4)]
    [SearchableString]
    public string? MediaType { get; set; }

    [IncludeInReport(Order = 5)]
    [SearchableString]
    public string? ShowType { get; set; }


    [IncludeInReport(Order = 6)]
    [SearchableString]
    public string? ArImageWebUrl { get; set; }

    [IncludeInReport(Order = 7)]
    [SearchableString]
    public string? EnImageWebUrl { get; set; }

    [IncludeInReport(Order = 8)]
    [SearchableString]
    public string? ArImageWebSmallUrl { get; set; }

    [IncludeInReport(Order = 9)]
    [SearchableString]
    public string? EnImageWebSmallUrl { get; set; }

    [IncludeInReport(Order = 10)]
    [SearchableString]
    public string? ArImageMobileUrl { get; set; }

    [IncludeInReport(Order = 11)]
    [SearchableString]
    public string? EnImageMobileUrl { get; set; }

    [IncludeInReport(Order = 12)]
    [SearchableString]
    public string? VideoLink { get; set; }


    [IncludeInReport(Order = 13)]
    [SearchableString]
    public string? FileLink { get; set; }

    [IncludeInReport(Order = 14)]
    public int? DisplayOrder { get; set; }


    [IncludeInReport(Order = 15)]
    public bool Hidden { get; set; }


    [IncludeInReport(Order = 16)]
    [SearchableString]
    public string? VideoPicture { get; set; }

    [IncludeInReport(Order = 17)]
    [SearchableString]
    public string? VideoPictureSmall { get; set; }

}
