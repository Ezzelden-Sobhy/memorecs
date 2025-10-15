using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Users;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Data.UnitOfWork;
using Domain.Models.Distributor;
using Domain.Models.Expenses;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Infrastructure;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class DistributorClientService : ServiceBase<DistributorClient>, IDistributorClientService
{
    private readonly IMapper _mapper;
    private readonly UnitOfWork _UoW;

    public DistributorClientService(IMapper mapper, UnitOfWork uoW)
    {
        _mapper = mapper;
        _UoW = uoW;
    }

    public async Task<JqueryDataTablesPagedResults<DistributorClientViewModel>> GetDistributorClients(
        JqueryDataTablesParameters table, int distributorId)
    {
        try
        {
            try
            {
                IQueryable<DistributorClient> query = _UoW.DistributorClientRepository.GetQuery()
                    .Where(e => e.DistributorId == distributorId).AsNoTracking();

                query = SearchOptionsProcessor<DistributorClientViewModel, DistributorClient>.Apply(query,
                    table.Columns);
                query = SortOptionsProcessor<DistributorClientViewModel, DistributorClient>.Apply(query, table);

                if (table.Search != null && !string.IsNullOrWhiteSpace(table.Search.Value))
                {
                    var q = table.Search.Value;
                    query = query.Where(e =>
                        e.Email!.ToLower().Contains(q) ||
                        e.Mobile.ToLower().Contains(q) ||
                        e.FullName.ToLower().Contains(q) ||
                        e.ReferenceNumber.ToLower().Contains(q)
                    );
                }

                var size = await query.CountAsync();

                var items = await query
                    .AsNoTracking()
                    .Skip(table.Start / table.Length * table.Length)
                    .Take(table.Length)
                    .ProjectTo<DistributorClientViewModel>(_mapper.ConfigurationProvider)
                    .ToArrayAsync();

                return new JqueryDataTablesPagedResults<DistributorClientViewModel>
                {
                    Items = items,
                    TotalSize = size
                };
            }
            catch (Exception ex)
            {
            }

            return new JqueryDataTablesPagedResults<DistributorClientViewModel>
            {
                TotalSize = 0
            };
        }
        catch (Exception e)
        {
        }

        return null;
    }

    public async Task<bool> AddAsync(DistributorClient distributorClient, string currentUserID)
    {
        try
        {
            distributorClient.CreatedById = currentUserID;
            await _UoW.DistributorClientRepository.AddAsync(distributorClient);
            if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
            {
                PushLog(Message(CommandResultType.CreationSuccess));
                return true;
            }
        }
        catch (Exception ex)
        {
        }

        PushLog(Message(CommandResultType.CreationFailed));

        return false;
    }

    public async Task<bool> UpdateStatusAsync(int id, Status status, int distributorId, string currentUserId)
    {
        try
        {
            var distributorClientDb = await _UoW.DistributorClientRepository.GetQuery().Where(e =>e.Id == id && e.DistributorId == distributorId)
                .FirstOrDefaultAsync();
            if (distributorClientDb != null)
            {
                distributorClientDb.Status = status;
                distributorClientDb.UpdatedById = currentUserId;

                _UoW.DistributorClientRepository.Update(distributorClientDb);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
        }

        PushLog(Message(CommandResultType.UpdateFailed));

        return false;
    }

    public async Task<bool> ValidateQrCode(DistributorCustomerSettingVM model)
    {
        try
        {
            var allow = !(await _UoW.DistributorClientRepository.GetQuery().Where(e =>
                    e.Distributor != null && e.Distributor.UserId == model.Id && e.ReferenceNumber == model.ReferenceNumber &&
                    (e.Status == Status.Approved || e.Status == Status.Pending))
                .AnyAsync());
            return allow;
        }
        catch (Exception e)
        {
        }

        return false;
    }

    public async Task<List<DistributorClientViewModel>> GetRequests(string clientUserId)
    {
      return await _UoW.DistributorClientRepository.GetQuery().Where(e => e.CreatedById == clientUserId)
            .OrderByDescending(e=>e.CreatedOnUtc).ThenByDescending(e=>e.Id)
            .ProjectTo<DistributorClientViewModel>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<EditDistributorCustomerSettingVM?> GetCustomerSettings(int customerId, int distributorId)
    {
        return await _UoW.DistributorClientRepository.GetQuery().Where(e => e.Id == customerId &&  e.DistributorId == distributorId)
            .ProjectTo<EditDistributorCustomerSettingVM>(_mapper.ConfigurationProvider)
            .AsNoTracking().FirstOrDefaultAsync();
        
    }
}