namespace ArchForge.Core.Application.Requests;

public class QueryParameters
{
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = int.MaxValue;
    public List<SortDescriptor> Sort { get; set; } = [];
    public object[]? Filter { get; set; } = null; 
    public List<GroupDescriptor> Group { get; set; } = [];

    public bool? IsActive { get; set; } 

    public bool RequireTotalCount { get; set; } = false;
    public bool RequireGroupCount { get; set; } = false;
    public List<SummaryDescriptor> TotalSummary { get; set; } = [];
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public long? DepartmentId { get; set; }
    public long? EmployeeId { get; set; }
    public long? CustomerId { get; set; }
    public byte? BranchId { get; set; }

    public bool Is
    {
        get { return RequireGroupCount && Group != null && Group.Count == 1; }
    }
}

public class SortDescriptor
{
    public string? Selector { get; set; }
    public bool Desc { get; set; } = false;
}

public class GroupDescriptor
{
    public string? Selector { get; set; }
    public string? GroupInterval { get; set; } = null;
    public bool IsExpanded { get; set; } = false;
    public bool Desc { get; set; } = false;
}

public class SummaryDescriptor
{
    public string? Selector { get; set; }
    public string? SummaryType { get; set; }
}
