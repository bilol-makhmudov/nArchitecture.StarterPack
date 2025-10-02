namespace ArchForge.Core.Persistence.Repositories;
public interface IEntityTimestamps
{
    DateTime ModifiedDate { get; set; }
    bool? IsActive { get; set; }
    bool? IsDeleted { get; set; }

}

