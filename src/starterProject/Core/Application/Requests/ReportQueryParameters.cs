namespace ArchForge.Core.Application.Requests;
public class ReportQueryParameters : QueryParameters
{
    public List<MetricDescriptor> Metrics { get; set; } = [];
}
