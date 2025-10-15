using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum InvoiceStatus
{
    [Display(Name = "Request To Sell")]
    RequestToSell,
    [Display(Name = "Completed")]
    Completed,
    [Display(Name = "Return Damaged")]
    ReturnDamaged,
    [Display(Name = "Return Unwanted")]
    ReturnUnwanted,
    [Display(Name = "Return Partially Accepted")]
    ReturnPartiallyAccepted,
    [Display(Name = "Return Partially Damaged")]
    ReturnPartiallyDamaged,
    [Display(Name = "Return Partially Damaged & Accepted")]
    ReturnPartiallyDamagedAndAccepted,
}


public enum InvoiceStep
{
    [Display(Name = "Pending")]
    Draft,
    [Display(Name = "Submitted")]
    Submitted,
    [Display(Name = "Published")]
    Published,
    [Display(Name = "Completed")]
    Completed,
    [Display(Name = "Partially Completed")]
    PartiallyCompleted,
    [Display(Name = "Closed")]
    Closed,
    [Display(Name = "Canceled")]
    Canceled,
}

public enum InvoicePayType
{
    [Display(Name = "UpFront")]
    UpFront,
    [Display(Name = "Partially")]
    Partially,
    [Display(Name = "Free")]
    Free,

}

public enum InvoiceItemStatus
{
    [Display(Name = "Damaged")]
    Damaged,
    [Display(Name = "Accepted")]
    Accepted,
    [Display(Name = "Returned")]
    Returned,
}
