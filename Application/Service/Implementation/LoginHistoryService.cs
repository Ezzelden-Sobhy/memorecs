using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels.LoginsHistory;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.LoginsHistory;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Implementation;

public class LoginHistoryService : ServiceBase, ILoginHistoryService
{
    private readonly UnitOfWork _UoW;
    private readonly IMapper _mapper;

    public LoginHistoryService(UnitOfWork uoW, IMapper mapper)
    {
        _UoW = uoW;
        _mapper = mapper;
    }

    public async Task<bool> AddLoginHistory(LoginHistoryVM loginHistoryVM)
    {
        try
        {
            var loginHistory = _mapper.Map<LoginHistory>(loginHistoryVM);
            await _UoW.LoginHistory.AddAsync(loginHistory);
            await _UoW.SaveChangesAsync(false);
            return true;
        }
        catch (Exception ex)
        {

        }
        return false;
    }

    public async Task<JqueryDataTablesPagedResults<LoginHistoryDatatable>> GetDatatable(JqueryDataTablesParameters table, string? userId = null)
    {

        try
        {
            var searchTxt = table.Search.Value;
            bool userIdIsNotFiltered = string.IsNullOrWhiteSpace(userId);
            return await _UoW.LoginHistory
                .GetDataTableProjectionAsync<LoginHistoryDatatable>(
                query: query => query.Where(e =>
                    (userIdIsNotFiltered || e.UserId == userId) &&
                    (e.IpAddress!.ToLower().Contains(searchTxt) ||
                    e.User.UserInfo.FullName!.ToLower().Contains(searchTxt) ||
                    e.User.Email!.ToLower().Contains(searchTxt))
                )
                , table: table
                , config: _mapper.ConfigurationProvider
                );
        }
        catch (Exception ex)
        {
        }
        return null;
    }
}
