using Application.Service.Interface.Base;
using Application.ViewModels.Feedbacks;
using Domain.Models;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IFeedbackService : IService
    {
        Task<IEnumerable<Feedback>> GetAllAsync(bool hidden = false);
        Task<IEnumerable<FeedbackVM>> GetFeedbackVMAsync(bool hidden = false);
        Task<Feedback?> GetFeedbackAsync(int id, bool hidden = false);
        Task<int> GetCountAsync();
        Task<bool> AddAsync(FeedbackDTO feedbackDto, string? language);
        Task<bool> DeleteAsync(int id);
        Task<JqueryDataTablesPagedResults<FeedbackDataTable>> GetFeedbackDataTableAsync(JqueryDataTablesParameters table);
    }
}
