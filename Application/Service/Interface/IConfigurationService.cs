using Application.Service.Interface.Base;
using Domain.Models;

namespace Application.Service.Interface
{
    public interface IConfigurationService : IService
    {
        public Task<IEnumerable<Configuration>> GetAllAsync(bool hidden = false);
        Task<IEnumerable<ConfigurationVM>> GetConfigurationVmAsync(bool hidden = false);
        public Task<Configuration?> GetConfigurationAsync(int id, bool hidden = false);
        public Task<Configuration?> GetFirstConfigurationAsync( bool hidden = false);

        public Task<bool> AddAsync(Configuration configuration);
        public Task<bool> UpdateAsync(Configuration configuration);
        public Task<bool> DeleteAsync(int id);
        public Task<bool> AnyAsync(int id);
    }
}
