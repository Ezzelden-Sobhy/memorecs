using Application.Service.Interface.Base;
using Application.ViewModels.Charts;
using Application.ViewModels.Lead;


namespace Application.Service.Interface
{
    public interface ILeadService : IService
    {
        public Task<IEnumerable<LeadLightVM>> GetAllAsync(bool hidden = false);

        Task<IEnumerable<LeadLightVM>?> GetLeadVmAsync(string language, bool hidden = false);

        public Task<LeadVM?> GetLeadAsync(int id, bool hidden = false);
        public Task<int> GetCountAsync();
        public Task<List<LeadStatusVM>> GetLeadStatusAsync(bool hidden = false);
        public Task<List<LeadSourceVM>> GetLeadSourceAsync(bool hidden = false);

        public Task<bool> AddAsync(LeadVM Lead);

        public Task<bool> UpdateAsync(LeadVM Lead);

        public Task<bool> DeleteAsync(int id, string currentUserId);

        public Task<bool> AnyAsync(int id);
        Task<List<DonutChart<int>>> GetTotalLeadsStatusPerMonth(DateTime startDate, DateTime endDate);
        Task<List<DonutChart<int>>> GetTotalLeadSourcePerMonth(DateTime startDate, DateTime endDate);
    }
}
