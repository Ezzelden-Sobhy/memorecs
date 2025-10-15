using Application.Service.Interface.Base;
using Application.ViewModels.Warehouse;
using Domain.Models.Warehouse.Treasury;

namespace Application.Service.Interface;

public interface IWarehouseTreasuryService : IService
{
    Task<bool> AddAsync(WarehouseTreasury warehouseTreasury);
    Task<WarehouseTreasury?> GetByWarehouseIdAsync(int warehouseId);

    Task<decimal> GetTotal();
    Task<bool> UpdateAsync(WarehouseTreasury warehouseTreasury);
    Task<WarehouseTreasuryDetailsVM?> GetWarehouseTreasuryDetailsVM(int warehouseId);

}