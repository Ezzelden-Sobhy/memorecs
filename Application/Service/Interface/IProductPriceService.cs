using Application.Service.Interface.Base;
using Application.ViewModels;


namespace Application.Service.Interface
{
    public interface IProductPriceService : IService
    {
        Task<IEnumerable<ProductPriceVM>> GetAllAsync(int productId, bool hidden = false);

        Task<IEnumerable<ProductPriceVM>?> GetProductPriceVmAsync(int productId, string language);

        Task<ProductPriceVM?> GetProductPriceAsync(int id, bool hidden = false);

        Task<bool> AddAsync(ProductPriceVM ProductPrice);

        Task<bool> UpdateAsync(ProductPriceVM ProductPrice);

        Task<bool> DeleteAsync(int id, string currentUserId);

        Task<bool> AnyAsync(int id);
    }
}
