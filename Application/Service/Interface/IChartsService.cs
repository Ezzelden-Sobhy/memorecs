using Application.ViewModels.HomePage;

namespace Application.Service.Interface
{
    public interface IChartsService
    {
        Task<HomeChartsVM> GetCharts(DateTime startDate, DateTime endDate);
    }
}
