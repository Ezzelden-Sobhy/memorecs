using Application.Service.Interface.Base;
using Application.ViewModels.Product;

namespace Application.Service.Interface
{
    public interface IProductSettingService : IService
    {
        public Task<IEnumerable<ProductSettingVM>> GetAllAsync(int productId,bool hidden = false);
        
        Task<IEnumerable<ProductSettingVM>?> GetProductSettingsVmAsync(int productId , bool hidden = false);
        Task<ProductSettingVM?> GetProductSettingVmAsync(int productId , bool hidden = false);
        
        public Task<ProductSettingVM?> GetProductSettingAsync(int productId, bool hidden = false);
        
        public Task<(bool, int)> AddAsync(ProductSettingVM ProductSetting);

        public Task<bool> UpdateAsync(ProductSettingVM ProductSetting);
        public Task<bool> ApplyQrSettingsAsync(int productId, CancellationToken ct = default);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
