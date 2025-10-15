using Application.Service.Interface.Base;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface ILogService : IService
    {
        Task<JqueryDataTablesPagedResults<LogViewModel>> GetLogs(JqueryDataTablesParameters table, string? userId = null);
        Task AddLogAsync(LogAddViewModel logAddViewModel);

    }
}
