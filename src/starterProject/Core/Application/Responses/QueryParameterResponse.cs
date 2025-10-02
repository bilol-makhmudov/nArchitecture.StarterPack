namespace ArchForge.Core.Application.Responses;
public class QueryParameterResponse<T>
{
    public List<T> Data { get; set; } = new List<T>();
    public long TotalCount { get; set; }
}
