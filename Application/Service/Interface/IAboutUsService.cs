using Application.Service.Interface.Base;
using Application.ViewModels.AboutUs;


namespace Application.Service.Interface
{
    public interface IAboutUsService : IService
    {
        public Task<IEnumerable<AboutUsVM>> GetAllAsync();
        public Task<IEnumerable<AboutUsWebVM>?> GetAboutUsWebVMAsync(string language);
        
        public Task<AboutUsVM?> GetCountryAsync(int id);
        

        public Task<bool> AddAsync(AboutUsVM Country);
        
        public Task<bool> UpdateAsync(AboutUsVM Country);
        
        public Task<bool> DeleteAsync(int id);
        
        public Task<bool> AnyAsync(int id);
    }
}
