using Application.ViewModels.Lead;

namespace Application.ViewModels.AdminHomeVM;

public class AdminHomeVM
{
    public int Leads { get; set; }
    public int Products { get; set; }
    public int Invoices { get; set; }
    public int InvoicesCompleted { get; set; }
    public int Partners { get; set; }
    public int Records { get; set; }
    public int UsedRecords { get; set; }
    public int DamagedRecords { get; set; }
    public int SoldRecords { get; set; }
    public int Feedbacks { get; set; }
    public int Requests { get; set; }
    public int RequestsPending { get; set; }
    public int PublishedInvoices { get; set; }
    public int CanceledInvoices { get; set; }
    public decimal MainTreasury { get; set; }
    public decimal WarehouseTreasuries { get; set; }
    public List<LeadStatusVM>? LeadStatus { get; set; }
    public List<LeadSourceVM>? LeadSource { get; set; }
}