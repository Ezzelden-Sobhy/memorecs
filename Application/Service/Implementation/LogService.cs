using Application.Service.Implementation.Base;
using Application.Service.Interface;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models;
using Domain.Models.NotificationHandlerVM;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Implementation
{
    public class LogService : ServiceBase, ILogService
    {

        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public LogService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }


        public async Task<JqueryDataTablesPagedResults<LogViewModel>> GetLogs(JqueryDataTablesParameters table, string? userId = null)
        {

            try
            {
                var searchTxt = table.Search.Value;
                bool userIdIsNotFiltered = string.IsNullOrWhiteSpace(userId);
                return await _UoW.LogRepository
                    .GetDataTableProjectionAsync<LogViewModel>(
                    query: query => query.Where(e =>
                        (userIdIsNotFiltered || e.ApplicationUserId == userId) &&
                        (e.Table!.ToLower().Contains(searchTxt) ||
                        e.Details!.ToLower().Contains(searchTxt) ||
                        e.IpAddress!.ToLower().Contains(searchTxt) ||
                        e.User.UserInfo.FullName!.ToLower().Contains(searchTxt) ||
                        e.User.Email!.ToLower().Contains(searchTxt))
                    )
                    , table: table
                    , config: _mapper.ConfigurationProvider
                    );
            }
            catch (Exception e)
            {
            }
            return null;
        }
        public async Task AddLogAsync(LogAddViewModel logAddViewModel)
        {
            try
            {
                var remoteAddress = string.IsNullOrWhiteSpace(logAddViewModel.IpAddress) ? "" : logAddViewModel.IpAddress.Split(",")[0];
                var log = new Log()
                {
                    IpAddress = remoteAddress,
                    ApplicationUserId = logAddViewModel.ApplicationUserId,
                    Action = logAddViewModel.Action,
                    Details = logAddViewModel.Details,
                    Table = logAddViewModel.Table,
                    CreatedOnUtc = Extantion.AddUtcTime(),
                    UpdatedOnUtc = Extantion.AddUtcTime(),
                    DisplayOrder = 10,
                    Hidden = false
                };
                await _UoW.LogRepository.AddAsync(log);
                await _UoW.SaveChangesAsync(isTransaction: false);
            }
            catch (Exception ex)
            {
            }
        }
    }
}
