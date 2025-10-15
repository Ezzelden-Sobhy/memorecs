using Application.Service.Interface.Base;
using Application.ViewModels.Warehouse;

namespace Application.Service.Interface
{
    public interface IWarehouseProductGenerateQRCodeRequestService : IService
    {
        Task<IEnumerable<WarehouseProductGenerateQRCodeRequestVM>> GetAllAsync(int WarehouseId, int WarehouseItemId, bool hidden = false);
        Task<IEnumerable<WarehouseProductGenerateQRCodeRequestVM>?> GetWarehouseProductGenerateQRCodeRequestVmAsync(string language, bool hidden = false);
        Task<WarehouseProductGenerateQRCodeRequestVM?> GetWarehouseProductGenerateQRCodeRequestAsync(int id, bool hidden = false);
        Task<int> GetPendingCountAsync();
        Task<int> GetCountAsync();
        Task<(bool, int)> AddAsync(WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequest);
        Task<(bool, int)> UpdateAsync(WarehouseProductGenerateQRCodeRequestVM warehouseProductGenerateQrCodeRequest);
        Task<(bool, int)> DeleteAsync(int id, string currentUserId);
        Task<(bool, int)> CancelAsync(int id, string currentUserId);
        Task<(bool, int)> ApproveAsync(int id, string currentUserId);
        Task<bool> AnyAsync(int id);
    }
}
