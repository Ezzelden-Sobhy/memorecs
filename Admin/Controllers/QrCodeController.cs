using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.QRCode;
using Application.ViewModels.Record;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageInvoices), nameof(Roles.ManageWarehouses))]
    public class QrCodeController : LoggedControllerBase
    {
        private readonly IRecordService _recordService;

        public QrCodeController(IRecordService recordService)
        {
            _recordService = recordService;
        }

        public IActionResult Index(QRCodeFilter filter )
        {
            ViewData["QRFilter"] = new QRCodeFilter()
            {
                InvoiceItemWithRecordId = filter.InvoiceItemWithRecordId,
                RecordLink = filter.RecordLink
                
            };
            return View(new RecordVM());
        }

        
        
        
        [HttpPost]
        public async Task<IActionResult> LoadTableQrCodes([FromBody] JqueryDataTablesParameters param,QRCodeFilter? filter)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _recordService.GetInvoiceRecords(param, filter);

                return new JsonResult(new JqueryDataTablesResult<RecordVM>
                {
                    Draw = param.Draw,
                    Data = results?.Items ?? null,
                    RecordsFiltered = results?.TotalSize ?? 0,
                    RecordsTotal = results?.TotalSize ?? 0
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }
    }
    
    
}
