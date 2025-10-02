namespace ArchForge.Core.Application.Requests;
public class MetricDescriptor
{
    public string Alias { get; set; } = default!;
    public string Func { get; set; } = default!;
    public string? Selector { get; set; }
    public bool Distinct { get; set; } = false;
}
