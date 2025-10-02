namespace ArchForge.Core.Application.Responses;
public class ReportPage<T>
{
    public List<T> Rows { get; set; } = [];
    public long TotalCount { get; set; }
    public Dictionary<string, object>? GrandTotals { get; set; }
}
