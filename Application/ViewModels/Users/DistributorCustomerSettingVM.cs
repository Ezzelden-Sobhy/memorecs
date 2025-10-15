using System.ComponentModel.DataAnnotations;
using Domain.Models.Constants;

namespace Application.ViewModels.Users;

public class DistributorCustomerSettingVM
{
    public string Id { get; set; }
    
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

    public int RecordLimit { get; set; }
    
    [Required(ErrorMessage = "This {0} field is required")]
    [Display(Name = "Reference Number")]
    public string ReferenceNumber { get; set; }

}

public class EditDistributorCustomerSettingVM : DistributorCustomerSettingVM
{
    public int DistributorClientId { get; set; }
    public QrCodeRecordPolicy DistributorPolicy { get; set; }

}