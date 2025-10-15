using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.ProductPrice;

namespace Application.Service.Implementation
{
    public class ProductPriceService : ServiceBase<ProductPrice>, IProductPriceService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ProductPriceService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }




        public async Task<bool> AddAsync(ProductPriceVM ProductPriceVM)
        {
            try
            {
                var ProductPrice = _mapper.Map<ProductPrice>(ProductPriceVM);
                await _UoW.ProductPriceRepository.AddAsync(ProductPrice);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.CreationSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return false;

        }


        public async Task<bool> UpdateAsync(ProductPriceVM ProductPriceVM)
        {

            try
            {
                var ProductPrice = _mapper.Map<ProductPrice>(ProductPriceVM);
                _UoW.ProductPriceRepository.Update(ProductPrice);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;
        }
        public async Task<bool> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.ProductPriceRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    _UoW.ProductPriceRepository.Update(city);

                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return true;
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.ProductPriceRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<ProductPriceVM>?> GetProductPriceVmAsync(int productId, string language)
        {
            return await _UoW.ProductPriceRepository.GetProjectionAsync<ProductPriceVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => e.ProductId == productId && !e.Deleted && !e.Hidden);
        }

        public async Task<ProductPriceVM?> GetProductPriceAsync(int id, bool hidden = false)
        {
            return await _UoW.ProductPriceRepository.GetFirstProjectionAsync<ProductPriceVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }


        public async Task<IEnumerable<ProductPriceVM>> GetAllAsync(int productId, bool hidden = false)
        {
            return await _UoW.ProductPriceRepository.GetProjectionAsync<ProductPriceVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.ProductId == productId && (hidden == false || e.Hidden != hidden));
        }







    }
}