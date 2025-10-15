using System.ComponentModel.DataAnnotations;

namespace Domain.Models;

public class BankInfo {

    [Display(Name = "Bank Name")]
    public int BankId { get; set; }
    
    [Display(Name = "Account Name")]
    public string? AccountName { get; set; }
    
    
    [Display(Name = "IBAN")]
    public string? IBAN { get; set; }
    
    
    [Display(Name = "Owner ID")]
    public string? OwnerID { get; set; }
    
}


public class BankInfoVM {

    [Display(Name = "Bank Name")]
    public int BankId { get; set; }
    
    [Display(Name = "Account Name")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string AccountName { get; set; }
    
    
    [Display(Name = "IBAN")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string IBAN { get; set; }
    
    
    [Display(Name = "Owner ID")]
    [Required(ErrorMessage = "This {0} field is required")]
    public string OwnerID { get; set; }
}
