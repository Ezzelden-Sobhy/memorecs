using Application.Service.Interface.Base;
using Application.ViewModels.LoginsHistory;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface;

public interface ILoginHistoryService : IService
{
    Task<bool> AddLoginHistory(LoginHistoryVM loginHistoryVM);
    Task<JqueryDataTablesPagedResults<LoginHistoryDatatable>> GetDatatable(JqueryDataTablesParameters table, string? userId = null);
}
