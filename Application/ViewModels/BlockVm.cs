using Domain.Models.Constants;
using Newtonsoft.Json;

namespace Application.ViewModels
{

    public class BlockVM
    {
        [JsonProperty(PropertyName = "title")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "content")]
        public string? Content { get; set; }

        [JsonProperty(PropertyName = "image")]
        public string? Picture { get; set; }

        [JsonProperty(PropertyName = "type")]
        public BlockType BlockType { get; set; }

    }


}
