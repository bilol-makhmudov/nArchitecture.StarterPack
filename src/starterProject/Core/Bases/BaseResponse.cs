namespace ArchForge.Core.Bases;

public sealed class BaseResponse<T>
{
    public bool Success { get; set; } = true;
    public int StatusCode { get; set; } = 200;
    public T? Data { get; set; }
    public string? Message { get; set; }
}
