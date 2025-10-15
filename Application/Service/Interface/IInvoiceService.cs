using Application.Service.Interface.Base;
using Application.ViewModels.Charts;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;
using Application.ViewModels.Record;
using Application.ViewModels.ReturnsVMs;
using Domain.Models.Constants;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.Service.Interface
{
    public interface IInvoiceService : IService
    {
        Task<IEnumerable<InvoiceVM>> GetAllAsync(bool hidden = false);

        Task<InvoiceVM?> GetInvoiceAsync(int id, bool hidden = false);
        Task<InvoiceTransactionVM?> GetInvoiceTransactionVMAsync(int id);

        Task<IEnumerable<SelectListItem>> GetReferenceInvoicesSelectListAsync(InvoicePayType invoicePayType, int? currentInvoiceId = null, int? partnerId = null, int? selectedId = null, int? WarehouseId = null, string? createdBy = null);


        //Task<bool> CalculateInvoicePrice(int invoiceId, string currentUserId);

        Task<(bool, int)> AddAsync(InvoiceVM Invoice);

        Task<(bool, int)> UpdateAsync(InvoiceVM Invoice);
        Task<ReturnItemsResult> ConfirmInvoice(ConfirmInvoiceVM model, string currentUserId);
        Task<(bool Succeeded, string? Error)> PublishInvoice(int invoiceId, string currentUserId);

        Task<bool> DeleteAsync(int id, string currentUserId);

        Task<bool> AnyAsync(int id);
        Task<bool> InvoiceHasChildAsync(int id);
        Task<int> GetCountAsync();
        Task<int> GetCompletedCountAsync();
        Task<byte[]> GenerateExcelForInvoiceItemsModifications(int invoiceReferenceId, InvoiceStatus status);
        Task<bool> UploadModifiedRecordsAsync(UploadModifiedRecords model);
        Task<string?> GetInvoiceNumberAsync(int id);
        Task<List<BarChart<int>>> GetTotalOrdersPerMonth(DateTime startDate, DateTime endDate);
        Task<List<BarChart<int>>> GetTotalActivePartner(DateTime startDate, DateTime endDate);
        Task<JqueryDataTablesPagedResults<InvoiceDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, InvoicesFilter filter, string? createdBy = null);
        Task<(bool Succeeded, string? Error)> CancelInvoice(int invoiceId, string currentUserId);
        Task<int> GetPublishedCountAsync();
        Task<int> GetCanceledCountAsync();
        Task<InvoiceTransactionInfoVM?> GetInvoiceTransactionInfoVM(int id);
        Task<InvoiceForPayVM?> GetInvoiceForPayVM(int id);
        Task<(bool Succeeded, string? Error)> PayPartialInvoiceAsync(InvoiceForPayVM invoiceForPayVM);
        Task<InvoicePaymentSummaryVM?> GetInvoicePaymentSummaryVM(int id);
    }
}
