using Application.Service.Interface.Base;
using Application.ViewModels.Material.MaterialItemSubject;


namespace Application.Service.Interface
{
    public interface IMaterialItemSubjectService : IService
    {
        public Task<IEnumerable<MaterialItemSubjectVM>> GetAllAsync(int materialItemId, bool hidden = false);
        
        Task<IEnumerable<MaterialItemSubjectVM>?> GetMaterialItemSubjectVmAsync( bool hidden = false);
        
        public Task<MaterialItemSubjectVM?> GetMaterialItemSubjectAsync(int id, int materialItemId, bool hidden = false);
        
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> AddAsync(MaterialItemSubjectVM MaterialItemSubject);
        
        public Task<bool> UpdateAsync(MaterialItemSubjectVM MaterialItemSubject);
        
        public Task<bool> DeleteAsync(int id,string currentUserId);
        
        public Task<bool> AnyAsync(int id);
    }
}
