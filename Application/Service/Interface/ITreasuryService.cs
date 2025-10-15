using Application.Service.Interface.Base;
using Application.ViewModels.Treasury;
using Domain.Models.Treasury;

namespace Application.Service.Interface;

public interface ITreasuryService : IService
{
    Task<decimal> GetTotal();
    Task<Treasury?> GetTreasuryAsync();
    Task<bool> UpdateTreasuty(Treasury treasury);
    Task<TreasuryInfoVM?> GetTreasuryInfoVMAsync();

    Task<(bool Succeeded, string? Error)> AddAmount(CreateTransactionVM model);

}