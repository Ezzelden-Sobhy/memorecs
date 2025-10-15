using Application.Service.Interface.Base;
using Application.ViewModels.Template;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface ITemplateService : IService
    {
        public Task<IEnumerable<TemplateVM>> GetAllAsync(bool hidden = false);
        
        Task<IEnumerable<TemplateVM>?> GetTemplateVmAsync( bool hidden = false);
        
        public Task<TemplateVM?> GetTemplateAsync(int id, bool hidden = false);
        
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> AddAsync(TemplateVM Template);
        
        public Task<bool> UpdateAsync(TemplateVM Template);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
        Task<SelectList> GetSelectListAsync(int? selectedId = null);
    }
}
