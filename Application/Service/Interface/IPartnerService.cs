using Application.Service.Interface.Base;
using Application.ViewModels.Partner;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IPartnerService : IService
    {
        public Task<IEnumerable<PartnerLightVM>> GetAllAsync(bool hidden = false);

        Task<IEnumerable<PartnerLightVM>?> GetPartnerVmAsync(string language, bool hidden = false);

        public Task<PartnerVM?> GetPartnerAsync(int id, bool hidden = false);

        public Task<int> GetCountAsync();


        public Task<SelectList> GetSelectListAsync(string language, int? selectedId = null);


        public Task<bool> AddAsync(PartnerVM Partner);

        public Task<bool> UpdateAsync(PartnerVM Partner);

        public Task<bool> DeleteAsync(int id);

        public Task<bool> AnyAsync(int id);
    }
}
