using Application.Service.Interface.Base;
using Domain.Models.Constants;

namespace Application.Service.Interface;

public interface IManageStockService : IService
{
    Task UpdateQrCodeWarehouseItemByStatus(RequestStatus status, int id);
    Task UpdateReservedWarehouseItemByStatus(RequestStatus status, int id,int quantity);
    Task UpdateSoldWarehouseItem(int invoiceId);
    Task<bool> AllowedItem(int WarehouseItemId, int quantity);
}