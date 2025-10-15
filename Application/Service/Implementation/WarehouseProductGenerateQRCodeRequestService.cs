using Application.Service.Implementation.Base;
using Application.Service.Interface;
using Application.ViewModels;
using Application.ViewModels.Warehouse;
using AutoMapper;
using Data.UnitOfWork;
using Domain.Models.Constants;
using Domain.Models.WarehouseProductGenerateQRCodeRequest;
using Microsoft.EntityFrameworkCore;


namespace Application.Service.Implementation
{
    public class WarehouseProductGenerateQRCodeRequestService : ServiceBase<WarehouseProductGenerateQRCodeRequest>, IWarehouseProductGenerateQRCodeRequestService
    {
        private readonly IMapper _mapper;
        private readonly UnitOfWork _UoW;
        public WarehouseProductGenerateQRCodeRequestService(IMapper mapper, UnitOfWork uoW)
        {
            _mapper = mapper;
            _UoW = uoW;
        }

        public async Task<(bool, int)> AddAsync(WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequestVm)
        {
            try
            {
                var item = _mapper.Map<WarehouseProductGenerateQRCodeRequest>(warehouseProductGenerateQrCodeRequestVm);
                await _UoW.WarehouseProductGenerateQRCodeRequestRepository.AddAsync(item);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    _UoW.WarehouseProductGenerateQRCodeRequestRepository.DetachEntity(item);

                    PushLog(Message(CommandResultType.CreationSuccess));
                    return (true, item.Id);
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.CreationFailed));

            return (false, 0);

        }



        public async Task<(bool, int)> UpdateAsync(WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequestVm)
        {

            try
            {
                var item = _mapper.Map<WarehouseProductGenerateQRCodeRequest>(warehouseProductGenerateQrCodeRequestVm);
                _UoW.WarehouseProductGenerateQRCodeRequestRepository.Update(item);
                if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                {
                    _UoW.WarehouseProductGenerateQRCodeRequestRepository.DetachEntity(item);

                    PushLog(Message(CommandResultType.UpdateSuccess));
                    return (true, item.Id);
                }
            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, 0);
        }
        public async Task<(bool, int)> DeleteAsync(int id, string currentUserId)
        {
            try
            {
                var city = await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetByIdAsync(id);
                if (city != null)
                {

                    city.UpdatedById = currentUserId;
                    city.Deleted = true;
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        _UoW.WarehouseProductGenerateQRCodeRequestRepository.Update(city);
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return (true, city.Id);
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.DeleteFailed));

            return (false, 0);
        }

        public async Task<(bool, int)> CancelAsync(int id, string currentUserId)
        {
            try
            {
                var item = await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetByIdAsync(id);
                if (item != null)
                {
                    item.UpdatedById = currentUserId;
                    item.RequestStatus = RequestStatus.Canceled;
                    _UoW.WarehouseProductGenerateQRCodeRequestRepository.Update(item);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        _UoW.WarehouseProductGenerateQRCodeRequestRepository.DetachEntity(item);
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return (true, item.Id);
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, 0);

        }

        public async Task<(bool, int)> ApproveAsync(int id, string currentUserId)
        {
            try
            {
                var item = await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetByIdAsync(id);
                if (item != null)
                {
                    item.UpdatedById = currentUserId;
                    item.RequestStatus = RequestStatus.Approved;
                    _UoW.WarehouseProductGenerateQRCodeRequestRepository.Update(item);
                    if (await _UoW.SaveChangesAsync(isTransaction: false) > 0)
                    {
                        _UoW.WarehouseProductGenerateQRCodeRequestRepository.DetachEntity(item);
                        PushLog(Message(CommandResultType.UpdateSuccess));
                        return (true, item.Id);
                    }
                }

            }
            catch (Exception ex)
            {

            }
            PushLog(Message(CommandResultType.UpdateFailed));

            return (false, 0);

        }

        public async Task<bool> AnyAsync(int id)
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.Any(e => e.Id == id && e.Hidden != true);
        }


        public async Task<IEnumerable<WarehouseProductGenerateQRCodeRequestVM>?> GetWarehouseProductGenerateQRCodeRequestVmAsync(string language, bool hidden = false)
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetProjectionAsync<WarehouseProductGenerateQRCodeRequestVM>(config: _mapper.ConfigurationProvider, language: language,
                predicate: e => hidden == false || e.Hidden != hidden);
        }

        public async Task<WarehouseProductGenerateQRCodeRequestVM?> GetWarehouseProductGenerateQRCodeRequestAsync(int id, bool hidden = false)
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetFirstProjectionAsync<WarehouseProductGenerateQRCodeRequestVM>(config: _mapper.ConfigurationProvider,
                predicate: e => e.Id == id && (hidden == false || e.Hidden != hidden));
        }


        public async Task<int> GetCountAsync()
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetQuery().AsNoTracking().Select(c => c.Id).CountAsync();
        }


        public async Task<int> GetPendingCountAsync()
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetQuery()
                .AsNoTracking()
                .Where(e => e.RequestStatus == RequestStatus.Pending)
                .Select(c => c.Id)
                .CountAsync();
        }


        public async Task<IEnumerable<WarehouseProductGenerateQRCodeRequestVM>> GetAllAsync(int WarehouseId, int WarehouseItemId, bool hidden = false)
        {
            return await _UoW.WarehouseProductGenerateQRCodeRequestRepository.GetProjectionAsync<WarehouseProductGenerateQRCodeRequestVM>(config: _mapper.ConfigurationProvider, language: "en",
                predicate: e => e.WarehouseId == WarehouseId && e.WarehouseItemId == WarehouseItemId && (hidden == false || e.Hidden != hidden));
        }
    }
}