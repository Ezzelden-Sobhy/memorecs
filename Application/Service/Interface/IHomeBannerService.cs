using Application.Service.Interface.Base;

using Application.ViewModels.HomePage;


namespace Application.Service.Interface
{
    public interface IHomeBannerService : IService
    {
        public Task<IEnumerable<BannerVM>> GetAllAsync();
                
        public Task<BannerVM?> GetAsync(int id);

        public  Task<BannerVM> GetFirstBanner();
        public  Task<BannerLightVM?> GetFirstLightBanner(string language);

        public Task<bool> AddAsync(BannerVM homeBannerVM);
        
        public Task<bool> UpdateAsync(BannerVM homeBannerVM);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);
    }
}
