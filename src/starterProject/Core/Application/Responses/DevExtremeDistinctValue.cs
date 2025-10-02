using Newtonsoft.Json;

namespace ArchForge.Core.Application.Responses;
public class DevExtremeDistinctValue
{
    [JsonProperty("text")]
    public string? Text { get; set; }

    [JsonProperty("value")]
    public object? Value { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }
}
