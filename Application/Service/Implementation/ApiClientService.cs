using AutoMapper;
using Domain.Models;
using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Data.UnitOfWork;

namespace Application.Service.Implementation
{
    public class ApiClientService : ServiceBase<ApiClient>, IApiClientService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public ApiClientService( IMapper mapper,   UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        public async Task<bool> CheckValidClient(string clientId, string clientToken)
        {
            
            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientToken))
                return false;
            
            var isValid = await _UoW.ApiClientRepository.Any(e =>e.Hidden != true && e.Active && e.ClientId == clientId && e.ClientToken == clientToken);
            return isValid;
        }

        public async Task<bool> AddAsync(ApiClient ApiClient)
        {

            try
            {
                await _UoW.ApiClientRepository.AddAsync(ApiClient);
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

        
        public async Task<bool> UpdateAsync(ApiClient ApiClient)
        {
            try
            {
                _UoW.ApiClientRepository.Update(ApiClient);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return false;

        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var apiClient = await _UoW.ApiClientRepository.GetByIdAsync(id);
                if (apiClient != null)
                {

                    apiClient.Deleted = true;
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
            PushLog(Message(CommandResultType.DeleteFailed));

            return false;
        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.ApiClientRepository.Any(e =>e.Id == id  && e.Hidden != true && e.Active );
        }

        public async Task<IEnumerable<ApiClientVM>> GetApiClientVmAsync(bool hidden = false)
        {
            return await _UoW.ApiClientRepository.GetProjectionAsync<ApiClientVM>(config: _mapper.ConfigurationProvider,
            predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<ApiClient?> GetApiClientAsync(int id, bool hidden = false)
        {
            return await _UoW.ApiClientRepository.GetFirstAsync(e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }

        public async Task<ApiClient?> GetFirstApiClientAsync( bool hidden = false)
        {
            return await _UoW.ApiClientRepository.GetFirstAsync(e => (hidden == false || e.Hidden != hidden));
        }

        public async Task<ApiClient?> GetValidClient(string clientId, string clientToken)
        {
            return await _UoW.ApiClientRepository.GetFirstAsync(e =>  e.ClientId == clientId && e.ClientToken == clientToken);
        }

        public async Task<IEnumerable<ApiClient>> GetAllAsync(bool hidden = false)
        {
            return await _UoW.ApiClientRepository.GetAsync(predicate: e => hidden == false || e.Hidden != hidden,
            orderBy: e => e.OrderBy(e => e.DisplayOrder).ThenByDescending(e => e.Id));
        }

    }
}
