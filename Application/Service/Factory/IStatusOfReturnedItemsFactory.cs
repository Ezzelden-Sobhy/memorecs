using Application.Service.Stratege;
using Domain.Models.Constants;

namespace Data.Services.Factory
{
    public interface IStatusOfReturnedItemsFactory
    {
        IReturenItemsStrategy? Create(InvoiceStatus invoiceStatus);
    }
}
