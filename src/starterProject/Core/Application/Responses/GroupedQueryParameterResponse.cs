using Newtonsoft.Json;

namespace ArchForge.Core.Application.Responses;
public class GroupedQueryParameterResponse<T>: QueryParameterResponse<T> 
{
    [JsonProperty("groupCount")] 
    public long? GroupCount { get; set; }
}
