using Application.ViewModels.Charts;
using System.Text.Json.Serialization;

namespace Application.ViewModels.HomePage
{
    public class HomeChartsVM
    {
        [JsonPropertyName("totalOrdersBarChart")]
        public List<BarChart<int>> TotalOrdersBarChart { get; set; }

        [JsonPropertyName("totalLeadStatusChart")]
        public List<DonutChart<int>> TotalLeadStatusChart { get; set; }

        [JsonPropertyName("totalLeadSourceChart")]
        public List<DonutChart<int>> TotalLeadSourceChart { get; set; }


        [JsonPropertyName("totalProductsChart")]
        public List<DonutChart<int>> TotalProductsChart { get; set; }

        [JsonPropertyName("totalActivePartnerBarChart")]
        public List<BarChart<int>> TotalActivePartnerBarChart { get; set; }


        [JsonPropertyName("totalRecordsChart")]
        public List<DonutChart<int>> TotalRecordsChart { get; set; }
    }
}
