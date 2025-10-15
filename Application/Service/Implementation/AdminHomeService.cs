using Application.Service.Interface;
using Application.ViewModels.AdminHomeVM;

namespace Application.Service.Implementation
{
    public class AdminHomeService : IAdminHomeService
    {
        private readonly ILeadService _leadService;
        private readonly IPartnerService _partnerService;
        private readonly IProductService _productService;
        private readonly IInvoiceService _invoiceService;
        private readonly IRecordService _recordService;
        private readonly IFeedbackService _feedbackService;
        private readonly ITreasuryService _treasuryService;
        private readonly IWarehouseTreasuryService _warehouseTreasuryService;
        private readonly IWarehouseProductGenerateQRCodeRequestService _warehouseProductGenerateQrCodeRequestService;

        public AdminHomeService(ILeadService leadService, IPartnerService partnerService, IRecordService recordService, IFeedbackService feedbackService, IWarehouseTreasuryService warehouseTreasuryService, ITreasuryService treasuryService, IProductService productService, IInvoiceService invoiceService, IWarehouseProductGenerateQRCodeRequestService warehouseProductGenerateQrCodeRequestService)
        {
            _leadService = leadService;
            _partnerService = partnerService;
            _recordService = recordService;
            _feedbackService = feedbackService;
            _warehouseTreasuryService = warehouseTreasuryService;
            _treasuryService = treasuryService;
            _productService = productService;
            _invoiceService = invoiceService;
            _warehouseProductGenerateQrCodeRequestService = warehouseProductGenerateQrCodeRequestService;

        }
        public async Task<AdminHomeVM> GetAdminHomeVM()
        {

            return new AdminHomeVM()
            {
                Leads = await _leadService.GetCountAsync(),
                Partners = await _partnerService.GetCountAsync(),
                Products = await _productService.GetCountAsync(),
                Invoices = await _invoiceService.GetCountAsync(),
                InvoicesCompleted = await _invoiceService.GetCompletedCountAsync(),
                PublishedInvoices = await _invoiceService.GetPublishedCountAsync(),
                CanceledInvoices = await _invoiceService.GetCanceledCountAsync(),
                Records = await _recordService.GetCountAsync(),
                UsedRecords = await _recordService.GetCountAsync(used: true),
                SoldRecords = await _recordService.GetSoldCountAsync(),
                DamagedRecords = await _recordService.GetDamagedCountAsync(),
                Feedbacks = await _feedbackService.GetCountAsync(),
                MainTreasury = await _treasuryService.GetTotal(),
                WarehouseTreasuries = await _warehouseTreasuryService.GetTotal(),
                Requests = await _warehouseProductGenerateQrCodeRequestService.GetCountAsync(),
                RequestsPending = await _warehouseProductGenerateQrCodeRequestService.GetPendingCountAsync()
            };
        }
    }
}
