using Application.Service.Interface.Base;
using Application.ViewModels;
using Domain.Models;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IPartnerRegistrationService : IService
    {
        public Task<IEnumerable<PartnerRegistration>> GetAllAsync(bool hidden = false);
        Task<IEnumerable<PartnerRegistrationVM>> GetFeedbackVMAsync(bool hidden = false);
        public Task<PartnerRegistration?> GetFeedbackAsync(int id, bool hidden = false);
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<bool> AddAsync(PartnerRegistration Feedback, string? language);
        public Task<bool> DeleteAsync(int id);
        public Task<JqueryDataTablesPagedResults<PartnerRegistrationDataTable>> GetFeedbackDataTableAsync(JqueryDataTablesParameters table);
    }
}
