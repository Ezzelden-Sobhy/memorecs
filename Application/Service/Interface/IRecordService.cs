using Application.Service.Interface.Base;
using Application.ViewModels;
using Application.ViewModels.Charts;
using Application.ViewModels.QRCode;
using Application.ViewModels.Record;
using Domain.Models.Invoice;
using Domain.Models.Record;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IRecordService : IService
    {
        Task<IEnumerable<RecordVM>> GetAllAsync(int WarehouseProductGenerateQRCodeRequestId, bool hidden = false);
        Task<IEnumerable<RecordVM>> GetAllByInvoiceItemIdAsync(int invoiceItemId);
        Task<IEnumerable<RecordVM>?> GetRecordsByOwnerId(string userId);
        Task<(int totalRecords, int activeRecords , int unActiveRecords)?> GetDashboardRecordsReportsByOwnerId(string userId);
        Task<RecordVM?> GetRecordByOwnerId(string userId, string? token = null);

        Task<JqueryDataTablesPagedResults<RecordVM>> GetRecords(JqueryDataTablesParameters table, int WarehouseItemId);
        Task<bool> SwitchToPrinted(int invoiceId, int invoiceItemId,List<int> unassigned);
        Task<JqueryDataTablesPagedResults<RecordVM>> GetInvoiceRecords(JqueryDataTablesParameters table, int invoiceItemId);
        Task<JqueryDataTablesPagedResults<RecordVM>?> GetInvoiceRecords(JqueryDataTablesParameters table,QRCodeFilter? filter);

        Task<RecordVM?> GetRecordAsync(int id, string? currentUserId);

        Task<bool> AddBulkAsync(int WarehouseProductGenerateQrCodeRequestId);
        Task<int> GetCountAsync(bool used = false);


        Task<bool> DeleteAsync(int id, string currentUserId);
        Task<bool> DeleteRecordAsync(string userId, string token);
        Task<bool> DeleteVoiceAsync(int id, string currentUserId);
        Task<bool> UnLockVoiceAsync(int id, string currentUserId);

        Task<bool> AnyAsync(int id);
        Task<Result> MoveQrCodesToInvoice(Invoice invoice);
        Task<IEnumerable<Record>> GetAllAsync(IEnumerable<int?> ids);
        Task<bool> UpdateRangeAsync(IEnumerable<Record> records);
        Task<RecordVM?> GetRecordByTokenAsync(string token);

        Task<bool> UpdateRecordSRC(string token, string src);
        Task<int> GetDamagedCountAsync();
        Task<int> GetSoldCountAsync();
        Task<List<DonutChart<int>>> GetTotalRecordsChart();


        Task<bool> UpdateRecordLink(string token, string link);
        Task<string?> VisitRecordLink(string token);
        Task<bool> AddRecordToUser(int id, string userId, string token);
        
        public Task<bool> ResetVoiceAsync(int recordId, string token , string? currentUserId = null);
        public Task<bool> ResetImagesAsync(int recordId, string token , string? currentUserId = null);
        public Task<bool> ResetLinkAsync(int recordId, string token , string? currentUserId = null);
        public Task<bool> ResetVideosAsync(int recordId, string token , string? currentUserId = null);
        public Task<bool> PublishVideoAsync(string token, string? currentUserId = null);
        public Task<bool> LockRecordAsync(string token, string? currentUserId = null);
        public Task<bool> PublishImageAsync(string token, string? currentUserId = null);
        
        
        Task<bool> RequestEditRecord(string code, string userId);
        

    }
}
