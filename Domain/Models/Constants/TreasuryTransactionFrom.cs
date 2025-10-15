using System.ComponentModel.DataAnnotations;

namespace Domain.Models.Constants;

public enum TreasuryTransactionFrom
{
    [Display(Name = "Invoice")]
    Invoice,
    [Display(Name = "Stakeholders")]
    Stakeholders,
    [Display(Name = "Sales Expenses")]
    SalesExpenses,
    [Display(Name = "Others")]
    Others,
    [Display(Name = "Treasury")]
    Treasury
}