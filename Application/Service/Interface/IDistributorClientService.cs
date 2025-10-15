using Application.Service.Interface.Base;
using Application.ViewModels.Users;
using Domain.Models.Distributor;
using Domain.Models.Expenses;
using JqueryDataTables.ServerSide.AspNetCoreWeb.Models;

namespace Application.Service.Interface
{
    public interface IDistributorClientService : IService
    {
        Task<JqueryDataTablesPagedResults<DistributorClientViewModel>> GetDistributorClients(JqueryDataTablesParameters table, int distributorId);
        Task<bool> AddAsync(DistributorClient model,string currentUserId);
        Task<bool> UpdateStatusAsync(int id, Status status, int distributorId,string currentUserId);
        Task<bool> ValidateQrCode(DistributorCustomerSettingVM model);
        Task<List<DistributorClientViewModel>> GetRequests(string clientUserId);
        Task<EditDistributorCustomerSettingVM?> GetCustomerSettings(int customerId, int distributorId);

    }
}
