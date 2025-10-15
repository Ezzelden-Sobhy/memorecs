using System.ComponentModel.DataAnnotations;
using Domain.Models;
using Domain.Models.Constants;

namespace Application.ViewModels.Users;

public class DistributorSettingVM
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Min Record Per Customer")]
    public int MinRecordPerCustomer { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Max Record Per Customer")]
    public int MaxRecordPerCustomer { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Policy")]
    public QrCodeRecordPolicy Policy { get; set; }
    
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Record Types")]
    public List<RecordType> RecordTypes { get; set; }

    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Logo")]
    [UIHint("PicUploader")]
    public string Logo { get; set; }
}