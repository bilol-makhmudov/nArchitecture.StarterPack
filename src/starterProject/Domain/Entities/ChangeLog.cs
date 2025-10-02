namespace Domain.Entities;
public class ChangeLog
{
    public long Id { get; set; }
    public string? EntityName { get; set; }
    public string? ChangeLogJson { get; set; }
}
