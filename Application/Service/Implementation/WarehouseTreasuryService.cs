using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.Warehouse.Treasury;
using Microsoft.EntityFrameworkCore;

namespace Application.Service.Implementation;

public class WarehouseTreasuryService : ServiceBase<WarehouseTreasury>, IWarehouseTreasuryService
{

    private readonly UnitOfWork _UoW;
    private readonly IMapper _mapper;
    public WarehouseTreasuryService(IMapper mapper, UnitOfWork uoW)
    {
        _UoW = uoW;
        _mapper = mapper;
    }

    public async Task<bool> AddAsync(WarehouseTreasury warehouseTreasury)
    {
        try
        {
            await _UoW.WarehouseTreasuryRepository.AddAsync(warehouseTreasury);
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
    public async Task<bool> UpdateAsync(WarehouseTreasury warehouseTreasury)
    {
        try
        {
            _UoW.WarehouseTreasuryRepository.Update(warehouseTreasury);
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
    public async Task<WarehouseTreasury?> GetByWarehouseIdAsync(int warehouseId)
    {
        return await _UoW.WarehouseTreasuryRepository.GetQuery(WriteContext: true).FirstOrDefaultAsync(e => e.WarehouseId == warehouseId);
    }

    public async Task<decimal> GetTotal()
    {
        return await _UoW.WarehouseTreasuryRepository.GetQuery().AsNoTracking().Select(e => e.Balance).SumAsync();
    }

    public async Task<WarehouseTreasuryDetailsVM?> GetWarehouseTreasuryDetailsVM(int warehouseId)
    {
        return await _UoW.WarehouseTreasuryRepository.GetFirstProjectionAsync<WarehouseTreasuryDetailsVM>(config: _mapper.ConfigurationProvider,
                   predicate: e => e.WarehouseId == warehouseId && !e.Deleted && !e.Hidden);
    }

}