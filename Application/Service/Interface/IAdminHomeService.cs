using Application.ViewModels.AdminHomeVM;

namespace Application.Service.Interface
{
    public interface IAdminHomeService
    {
        Task<AdminHomeVM> GetAdminHomeVM();
    }
}
