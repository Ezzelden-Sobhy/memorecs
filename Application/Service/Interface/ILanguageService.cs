using Application.Service.Interface.Base;
using Application.ViewModels.Language;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ILanguageService : IService
    {
        public Task<IEnumerable<LanguageVM>> GetAllAsync(bool hidden = false);
        
        Task<IEnumerable<LanguageVM>?> GetLanguageVmAsync( bool hidden = false);
        
        public Task<LanguageVM?> GetLanguageAsync(int id, bool hidden = false);
        
        public Task<int> GetCountAsync(bool hidden = false);

         Task<SelectList> GetSelectList(int? selectedId = null);
       

        public Task<bool> AddAsync(LanguageVM Language);
        
        public Task<bool> UpdateAsync(LanguageVM Language);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
