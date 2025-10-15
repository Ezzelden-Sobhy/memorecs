using System.IO.Compression;
using Admin.Controllers.Base;
using Application.Service.Interface;
using Application.ViewModels.Record;
using Domain.Models;
using Domain.Models.Constants;
using IoC.Services.Middleware;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using System.Text;
using Application.Service.Helpers;
using Data.Service;
using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using SkiaSharp;
using Image = iText.Layout.Element.Image;

namespace Admin.Controllers
{
    [RequiredRoles(nameof(Roles.Admin), nameof(Roles.ManageInvoices), nameof(Roles.Sales))]
    public class RecordsController : LoggedControllerBase
    {
        private readonly IRecordService _recordService;
        private readonly IProductService _productService;
        private readonly IWebHostEnvironment _hostEnvironment;
        public string _templatePath { get; set; } = "pdf_templates/qr_template.pdf";
        private readonly float _qrCodeX = 300f; // Adjust based on your template
        private readonly float _qrCodeY = 400f; // Adjust based on your template
        private readonly float _qrCodeWidth = 400f;
        private readonly float _qrCodeHeight = 400f;

        public RecordsController(IRecordService RecordiesService, IMediator mediator,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContext, IRecordService recordService, IWebHostEnvironment hostEnvironment,
            IProductService productService)
            : base(RecordiesService, mediator, httpContext, userManager)
        {
            _recordService = recordService;
            _hostEnvironment = hostEnvironment;
            _productService = productService;
        }


        // GET: RecordyController
        public async Task<ActionResult> Index(int invoiceId, int invoiceItemId)
        {
            return View(new RecordVM());
        }


        [HttpPost]
        public async Task<IActionResult> LoadTableInvoiceRecords([FromBody] JqueryDataTablesParameters param,
            int invoiceId, int invoiceItemId)
        {
            try
            {
                HttpContext.Session.SetString(nameof(JqueryDataTablesParameters), JsonConvert.SerializeObject(param));
                var results = await _recordService.GetInvoiceRecords(param, invoiceItemId);

                return new JsonResult(new JqueryDataTablesResult<RecordVM>
                {
                    Draw = param.Draw,
                    Data = results.Items,
                    RecordsFiltered = results.TotalSize,
                    RecordsTotal = results.TotalSize
                });
            }
            catch (Exception e)
            {
                Console.Write(e.Message);
                return new JsonResult(new { error = "Internal Server Error" });
            }
        }


        [HttpGet]
        public async Task<ActionResult> GetQrCode(int invoiceId, int invoiceItemId, int id)
        {
            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var record = await _recordService.GetRecordAsync(id, currentUserId);
            return PartialView("_QRCode", record?.RecordLink);
        }


        public async Task<byte[]?> DownloadQrCodesWithPDF(int invoiceId, int invoiceItemId, string productPdfPath )
        {
            var getAllQrCode = await _recordService.GetAllByInvoiceItemIdAsync(invoiceItemId);
            var _data = getAllQrCode.Select(e => new { e.RecordLink, e.InvoiceItemWithRecordId }).ToList();

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var item in _data.Where(e => e.InvoiceItemWithRecordId > 0 && e.RecordLink != null))
                    {
                        var base64Code = item.RecordLink.ToRecordToken();

                        var link = Config.Website + Config.RecordPath + base64Code;

                        // Generate QR code
                        var qrCodeBytes =
                            HelperMethods.GenerateQRCodeImage(link, item.InvoiceItemWithRecordId.ToString());


                        // Overlay QR code on PDF template
                        byte[] overlaidPdfBytes =await OverlayQRCodeOnTemplate(qrCodeBytes, productPdfPath);

                     
                        // Add to ZIP
                        var zipEntry = archive.CreateEntry($"{item.InvoiceItemWithRecordId}.pdf");
                        using (var zipEntryStream = zipEntry.Open())
                        using (var imageStream = new MemoryStream(overlaidPdfBytes))
                        {
                            await imageStream.CopyToAsync(zipEntryStream);
                        }
                    }
                }

                return memoryStream.ToArray();
            }
        }

        public async Task<byte[]?> DownloadQrCodesWithoutPDF(int invoiceId, int invoiceItemId)
        {
            var getAllQrCode = await _recordService.GetAllByInvoiceItemIdAsync(invoiceItemId);
            var _data = getAllQrCode.Select(e => new { e.RecordLink, e.InvoiceItemWithRecordId }).ToList();

            using (var memoryStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var item in _data.Where(e => e.InvoiceItemWithRecordId > 0 && e.RecordLink != null))
                    {
                        var base64Code = item.RecordLink.ToRecordToken();
                        var link = Config.Website + Config.RecordPath + base64Code;
                        var qrImage =
                            HelperMethods.GenerateQRCodeImage(link, item.InvoiceItemWithRecordId.ToString());
                        using (var qrStream = new MemoryStream())
                        {
                            using (var image = SKImage.FromEncodedData(qrImage))
                            {
                                using (var data = image.Encode(SKEncodedImageFormat.Png, 100))
                                {
                                    data.SaveTo(qrStream);
                                }
                            }

                            qrStream.Seek(0, SeekOrigin.Begin);

                            var zipEntry = archive.CreateEntry($"{item.InvoiceItemWithRecordId.ToString()}.png");
                            using (var zipEntryStream = zipEntry.Open())
                            {
                                qrStream.CopyTo(zipEntryStream);
                            }
                        }
                    }
                }

                return memoryStream.ToArray();
            }
        }


        private async Task<byte[]> OverlayQRCodeOnTemplate(byte[] qrCodeBytes, string productPdfPath)
        {
            using (var outputStream = new MemoryStream())
            {
                var fileStream = await HelperMethods.GetObject(productPdfPath, Config.AWSBucketAssets);
                // Load the template PDF
                using (var pdfDoc = new PdfDocument(
                           new PdfReader(fileStream),
                           new PdfWriter(outputStream)))
                {
                    // Get the first page of the PDF
                    var page = pdfDoc.GetFirstPage();
                    var pageSize = page.GetPageSize();

                    // Dynamically get page dimensions
                    float pageWidth = pageSize.GetWidth();
                    float pageHeight = pageSize.GetHeight();

                    // Load QR code as an image
                    var qrImageData = ImageDataFactory.Create(qrCodeBytes);
                    var qrImage = new Image(qrImageData);

                    // Dynamically scale QR code (if needed) to fit a percentage of the page
                    float qrCodeMaxDimension =
                        Math.Min(pageWidth, pageHeight) * 0.53f; // 30% of the smaller page dimension
                    qrImage.ScaleToFit(qrCodeMaxDimension, qrCodeMaxDimension);

                    // Calculate the center position of the QR code
                    float centerX = ((pageWidth - qrImage.GetImageScaledWidth()) / 2);
                    float centerY = ((pageHeight - qrImage.GetImageScaledHeight()) / 2);

                    // Set the QR code's position
                    qrImage.SetFixedPosition(centerX, centerY + 8f);

                    // Add the QR code to the page
                    var document = new Document(pdfDoc);
                    document.Add(qrImage);
                    document.Close();
                }

                // Return the modified PDF as a byte array
                return outputStream.ToArray();
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SwitchRecordPrinted(int invoiceId, int invoiceItemId, List<int> unassigned)
        {
            try
            {
                var result = await _recordService.SwitchToPrinted(invoiceId, invoiceItemId, unassigned);
                if (result)
                {
                    return Json(new { status = "success" });
                }
            }
            catch
            {
            }

            return Json(new { status = "failed" });
        }


        [HttpGet]
        public async Task<IActionResult> DownloadQrCodes(int invoiceId, int invoiceItemId)
        {
            try
            {
                var productPdf = await _productService.GetProductByInvoiceItemIdAsync(invoiceItemId);
                if (!string.IsNullOrWhiteSpace(productPdf))
                {
                    var qrCodesMemoryStream = await DownloadQrCodesWithPDF(invoiceId, invoiceItemId, productPdf);

                    if (qrCodesMemoryStream != null)
                        return File(qrCodesMemoryStream, "application/zip", $"{invoiceItemId}.zip");
                }
                else
                {
                    var qrCodesMemoryStream = await DownloadQrCodesWithoutPDF(invoiceId, invoiceItemId);

                    if (qrCodesMemoryStream != null)
                        return File(qrCodesMemoryStream, "application/zip", $"{invoiceItemId}.zip");
                }

                return Json(new { Status = "Failed To export qr codes" });
            }
            catch (Exception ex)
            {
                // Log the error
                return StatusCode(500, "An error occurred while generating QR codes");
            }
        }


        public async Task<JsonResult> JsonRecordDelete(int invoiceId, int invoiceItemId, int id)
        {
            if (id == 0)
            {
                return Json("Failed");
            }

            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _recordService.DeleteVoiceAsync(id, currentUserId);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }
        
        public async Task<JsonResult> JsonRecordUnlock(int invoiceId, int invoiceItemId, int id)
        {
            if (id == 0)
            {
                return Json("Failed");
            }

            var currentUserId = this.User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _recordService.DeleteVoiceAsync(id, currentUserId);
            if (result)
            {
                return Json("Removed");
            }

            return Json("Failed");
        }


        public async Task<bool> IsRecordExist(int id)
        {
            return await _recordService.AnyAsync(id);
        }
    }
}