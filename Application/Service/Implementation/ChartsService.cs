using Application.Service.Interface;
using Application.ViewModels.HomePage;

namespace Application.Service.Implementation
{
    public class ChartsService : IChartsService
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceItemService _invoiceItemService;
        private readonly ILeadService _leadService;
        private readonly IRecordService _recordService;

        public ChartsService(IInvoiceService invoiceService, ILeadService leadService, IInvoiceItemService invoiceItemService, IRecordService recordService)
        {
            _invoiceService = invoiceService;
            _invoiceItemService = invoiceItemService;
            _leadService = leadService;
            _recordService = recordService;
        }


        public async Task<HomeChartsVM> GetCharts(DateTime startDate, DateTime endDate)
        {
            return new HomeChartsVM
            {
                TotalOrdersBarChart = await _invoiceService.GetTotalOrdersPerMonth(startDate, endDate),
                TotalLeadStatusChart = await _leadService.GetTotalLeadsStatusPerMonth(startDate, endDate),
                TotalLeadSourceChart = await _leadService.GetTotalLeadSourcePerMonth(startDate, endDate),
                TotalProductsChart = await _invoiceItemService.GetProductInOrders(startDate, endDate),
                TotalActivePartnerBarChart = await _invoiceService.GetTotalActivePartner(startDate, endDate),
                TotalRecordsChart = await _recordService.GetTotalRecordsChart()

            };
        }
    }
}
