using System.Text.Json.Serialization;

namespace Application.ViewModels.Charts
{
    public class DonutChart<T>
    {
        [JsonPropertyName("label")]
        public string Label { get; set; }

        [JsonPropertyName("values")]
        public T Values { get; set; }
    }
}
