using Application.Service.Interface.Base;
using Domain.Models;

namespace Application.Service.Interface
{
    public interface IApiClientService : IService
    {
        public Task<IEnumerable<ApiClient>> GetAllAsync(bool hidden = false);
        Task<IEnumerable<ApiClientVM>> GetApiClientVmAsync(bool hidden = false);
        public Task<ApiClient?> GetApiClientAsync(int id, bool hidden = false);
        public Task<ApiClient?> GetFirstApiClientAsync( bool hidden = false);
        
        public Task<ApiClient?> GetValidClient(string clientId, string clientToken);
        public Task<bool> CheckValidClient(string clientId, string clientToken);

        public Task<bool> AddAsync(ApiClient ApiClient);
        public Task<bool> UpdateAsync(ApiClient ApiClient);
        public Task<bool> DeleteAsync(int id);
        public Task<bool> AnyAsync(int id);
    }
}
