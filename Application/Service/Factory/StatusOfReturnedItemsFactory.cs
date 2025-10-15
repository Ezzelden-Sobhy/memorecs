using Application.Service.Stratege;
using Data.Services.Stratege;
using Domain.Models.Constants;

namespace Data.Services.Factory
{
    public class StatusOfReturnedItemsFactory : IStatusOfReturnedItemsFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public StatusOfReturnedItemsFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public IReturenItemsStrategy? Create(InvoiceStatus invoiceStatus)
        {
            return invoiceStatus switch
            {
                InvoiceStatus.RequestToSell => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(RequestToSell)),
                InvoiceStatus.ReturnDamaged => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(ReturnDamaged)),
                InvoiceStatus.ReturnUnwanted => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(ReturnUnwanted)),
                InvoiceStatus.ReturnPartiallyAccepted => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(ReturnPartiallyAccepted)),
                InvoiceStatus.ReturnPartiallyDamaged => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(ReturnPartiallyDamaged)),
                InvoiceStatus.ReturnPartiallyDamagedAndAccepted => (IReturenItemsStrategy?)_serviceProvider.GetService(typeof(ReturnPartiallyDamagedAndAccepted)),
                _ => null,
            };
        }


    }
}
