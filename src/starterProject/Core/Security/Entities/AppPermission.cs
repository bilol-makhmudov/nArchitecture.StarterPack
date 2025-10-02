using ArchForge.Core.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ArchForge.Core.Security.Entities;
public class AppPermission<TId> : Entity<TId>
{
    public byte AppPermissionTypeId { get; set; }
    public int? ParentAppPermissionId { get; set; }
    public HierarchyId? Hierarchy { get; set; }
    public string GroupName { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public bool Secured { get; set; }
    public int SortId { get; set; }
    public bool IsSelectable { get; set; }

    public AppPermission()
    {
        AppPermissionTypeId = default!;
        ParentAppPermissionId = null;
        GroupName = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
        Secured = default!;
        SortId = default!;
    }

    public AppPermission(byte appPermissionTypeId, string groupName, string name, string description, bool secured, int sortId)
    {
        GroupName = groupName;
        Name = name;
        Description = description;
        AppPermissionTypeId = appPermissionTypeId;
        Secured = secured;
        SortId = sortId;
    }

    public AppPermission(TId id, byte appPermissionTypeId, string groupName, string name, string description, bool secured, int sortId) : base(id)
    {
        GroupName = groupName;
        Name = name;
        Description = description;
        AppPermissionTypeId = appPermissionTypeId;
        Secured = secured;
        SortId = sortId;
    }
}

