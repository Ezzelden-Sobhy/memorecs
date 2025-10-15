using Domain.Models.Constants;
using System.ComponentModel.DataAnnotations;

namespace Application.ViewModels.Record
{
    public class UploadModifiedRecords
    {
        public int Id { get; set; }
        public int? ReferenceInvoiceId { get; set; }
        public InvoiceStatus InvoiceStatus { get; set; }

        [UIHint("FileUploader")]
        [Display(Name = "Items Excel Modifications")]
        [Required(ErrorMessage = "File is required")]
        public string ItemsExcelModifications { get; set; }
    }
}
