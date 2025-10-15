using Application.Service.Interface.Base;
using Application.ViewModels.Invoices;
using Application.ViewModels.Warehouse;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Application.Service.Interface
{
    public interface IWarehouseService : IService
    {
        public Task<IEnumerable<WarehouseVM>> GetAllAsync(bool hidden = false);

        Task<IEnumerable<WarehouseVM>?> GetWarehouseVmAsync(string language, bool hidden = false);

        public Task<WarehouseVM?> GetWarehouseAsync(int id, bool hidden = false);
        public Task<int> GetCountAsync(bool hidden = false);

        public Task<SelectList> GetSelectListAsync(string language, int? selectedId = null);

        public Task<bool> AddAsync(WarehouseVM warehouse);

        public Task<bool> UpdateAsync(WarehouseVM warehouse);
        public Task<bool> DeleteAsync(int id, string currentUserId);

        public Task<bool> AnyAsync(int id);
        public Task<bool> IsNameExistsAsync(string name);

        Task<MultiSelectList> GetMultiSelectList();
        Task<JqueryDataTablesPagedResults<WareHouseDatatableVM>> GetDatatableAsync(JqueryDataTablesParameters table, string? createdBy = null,WareHouseFilter? WareHouseFilter = null);

    }
}
