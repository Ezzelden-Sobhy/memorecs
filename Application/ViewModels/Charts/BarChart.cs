using System.Text.Json.Serialization;

namespace Application.ViewModels.Charts
{
    public class BarChart<T>
    {
        [JsonPropertyName("month")]
        public string Month { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }
    }
}
