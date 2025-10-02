namespace ArchForge.Core.Persistence.Repositories;
public interface IQuery<T>
{
    IQueryable<T> Query();
}

