using Application.Service.Interface.Base;
using Application.ViewModels.Users;
using Domain.Models.Distributor;


namespace Application.Service.Interface
{
    public interface IDistributorService : IService
    {
       
        public Task<bool> AddAsync(Distributor distributor);

        public Task<bool> UpdateAsync(Distributor distributor);
        
        Task<EditDistributorUserVM?> GetDistributorAsync(string id);


    }
}
