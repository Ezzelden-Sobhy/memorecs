using Application.Service.Interface.Base;
using Application.ViewModels.StakeHolderTransaction;
using Application.ViewModels.Treasury;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IStakeHolderTransaction : IService
    {
        Task<bool> AddAsync(StakeHolderTransactionVM stakeHolderTransactionVM);

        Task<IEnumerable<StakeHolderTransactionVM>> GetAllAsync(bool hidden = false);
        Task<StakeHolderTransactionVM?> GetStakeHolderTransactionAsync(int id, bool hidden = false);
        Task<bool> UpdateAsync(StakeHolderTransactionVM Product);
        Task<bool> DeleteAsync(int id, string currentUserId);

        Task<bool> AnyAsync(int id);
        Task<JqueryDataTablesPagedResults<StakeholderTransactionDatatable>> GetDatatableAsync(JqueryDataTablesParameters table, string stakeholderId,ManageTreasuryFilter ?filter=null);
    }
}
