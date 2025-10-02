using ArchForge.Core.Persistence.Dynamic;
using ArchForge.Core.Persistence.Paging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Query;
using System.Collections;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Reflection;

namespace ArchForge.Core.Persistence.Repositories;

public class EfRepositoryBase<TEntity, TEntityId, TContext> : IAsyncRepository<TEntity, TEntityId>, IRepository<TEntity, TEntityId>
    where TEntity : Entity<TEntityId>
    where TContext : DbContext
{
    protected readonly TContext Context;

    public EfRepositoryBase(TContext context)
    {
        Context = context;
    }

    public IQueryable<TEntity> Query()
    {
        return Context.Set<TEntity>();
    }

    protected virtual void EditEntityPropertiesToAdd(TEntity entity)
    {
        entity.ModifiedDate = DateTime.UtcNow;
    }

    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        EditEntityPropertiesToAdd(entity);
        await Context.AddAsync(entity, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<ICollection<TEntity>> AddRangeAsync(
        ICollection<TEntity> entities,
        CancellationToken cancellationToken = default
    )
    {
        foreach (TEntity entity in entities)
            EditEntityPropertiesToAdd(entity);
        await Context.AddRangeAsync(entities, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return entities;
    }

    protected virtual void EditEntityPropertiesToUpdate(TEntity entity)
    {
        entity.ModifiedDate = DateTime.UtcNow;
    }

    public async Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        EditEntityPropertiesToUpdate(entity);
        Context.Update(entity);
        await Context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<ICollection<TEntity>> UpdateRangeAsync(
        ICollection<TEntity> entities,
        CancellationToken cancellationToken = default
    )
    {
        foreach (TEntity entity in entities)
            EditEntityPropertiesToUpdate(entity);
        Context.UpdateRange(entities);
        await Context.SaveChangesAsync(cancellationToken);
        return entities;
    }

    public async Task<TEntity> DeleteAsync(TEntity entity, bool permanent = false, CancellationToken cancellationToken = default)
    {
        // WorkGroup veya EmployeeWorkGroup'u soft delete ederken One-to-One iliskisi kontrolünü atlamak için
        // CheckHasEntityHaveOneToOneRelation(entity); çagrisi artik burada yok veya içi bosaltildi.
        await SetEntityAsDeleted(entity, permanent, isAsync: true, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<ICollection<TEntity>> DeleteRangeAsync(
        ICollection<TEntity> entities,
        bool permanent = false,
        CancellationToken cancellationToken = default
    )
    {
        foreach (TEntity entity in entities)
        {
            // WorkGroup veya EmployeeWorkGroup'u soft delete ederken One-to-One iliskisi kontrolünü atlamak için
            // CheckHasEntityHaveOneToOneRelation(entity); çagrisi artik burada yok veya içi bosaltildi.
            await SetEntityAsDeleted(entity, permanent, isAsync: true, cancellationToken);
        }
        await Context.SaveChangesAsync(cancellationToken);
        return entities;
    }

    public async Task<IPaginate<TEntity>> GetListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        if (orderBy != null)
            return await orderBy(queryable).ToPaginateAsync(index, size, from: 0, cancellationToken);
        return await queryable.ToPaginateAsync(index, size, from: 0, cancellationToken);
    }
    public async Task<IEnumerable<TEntity>> GetAllListAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        if (orderBy != null)
            return await orderBy(queryable).ToEnumerable(cancellationToken);

        return await queryable.ToEnumerable(cancellationToken);
    }

    public async Task<TEntity?> GetAsync(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        return await queryable.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<TEntityId?> GetMaxAsync(
        Expression<Func<TEntity, TEntityId>> selector,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query().AsNoTracking().IgnoreQueryFilters();
        return await queryable.MaxAsync(selector, cancellationToken);
    }

    public async Task<IPaginate<TEntity>> GetListByDynamicAsync(
        DynamicQuery dynamic,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query().ToDynamic(dynamic);
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        return await queryable.ToPaginateAsync(index, size, from: 0, cancellationToken);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        return await queryable.AnyAsync(cancellationToken);
    }

    public TEntity Add(TEntity entity)
    {
        EditEntityPropertiesToAdd(entity);
        Context.Add(entity);
        Context.SaveChanges();
        return entity;
    }

    public ICollection<TEntity> AddRange(ICollection<TEntity> entities)
    {
        foreach (TEntity entity in entities)
            EditEntityPropertiesToAdd(entity);
        Context.AddRange(entities);
        Context.SaveChanges();
        return entities;
    }

    public TEntity Update(TEntity entity)
    {
        EditEntityPropertiesToUpdate(entity); // Burasi 'EditEntityPropertiesToAdd' idi, 'EditEntityPropertiesToUpdate' olarak düzeltildi.
        Context.Update(entity);
        Context.SaveChanges();
        return entity;
    }

    public ICollection<TEntity> UpdateRange(ICollection<TEntity> entities)
    {
        foreach (TEntity entity in entities)
            EditEntityPropertiesToUpdate(entity); // Burasi 'EditEntityPropertiesToAdd' idi, 'EditEntityPropertiesToUpdate' olarak düzeltildi.
        Context.UpdateRange(entities);
        Context.SaveChanges();
        return entities;
    }

    public virtual async Task<int> UpdateFieldsSave<T>(T entity, params Expression<Func<T, object>>[] includeProperties) where T : class
    {
        var dbEntry = Context.Entry(entity);
        foreach (var includeProperty in includeProperties)
        {
            dbEntry.Property(includeProperty).IsModified = true;
        }
        int i = await Context.SaveChangesAsync();
        return i;
    }

    public TEntity Delete(TEntity entity, bool permanent = false)
    {
        // WorkGroup veya EmployeeWorkGroup'u soft delete ederken One-to-One iliskisi kontrolünü atlamak için
        // CheckHasEntityHaveOneToOneRelation(entity); çagrisi artik burada yok veya içi bosaltildi.
        SetEntityAsDeleted(entity, permanent, isAsync: false).Wait();
        Context.SaveChanges();
        return entity;
    }

    public ICollection<TEntity> DeleteRange(ICollection<TEntity> entities, bool permanent = false)
    {
        foreach (TEntity entity in entities)
        {
            // WorkGroup veya EmployeeWorkGroup'u soft delete ederken One-to-One iliskisi kontrolünü atlamak için
            // CheckHasEntityHaveOneToOneRelation(entity); çagrisi artik burada yok veya içi bosaltildi.
            SetEntityAsDeleted(entity, permanent, isAsync: false).Wait();
        }
        Context.SaveChanges();
        return entities;
    }

    public TEntity? Get(
        Expression<Func<TEntity, bool>> predicate,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        return queryable.FirstOrDefault(predicate);
    }

    public IPaginate<TEntity> GetList(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        if (orderBy != null)
            return orderBy(queryable).ToPaginate(index, size);
        return queryable.ToPaginate(index, size);
    }

    public IPaginate<TEntity> GetListByDynamic(
        DynamicQuery dynamic,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true
    )
    {
        IQueryable<TEntity> queryable = Query().ToDynamic(dynamic);
        if (!enableTracking)
            queryable = queryable.AsNoTracking();
        if (include != null)
            queryable = include(queryable);
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        return queryable.ToPaginate(index, size);
    }

    public bool Any(
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IIncludableQueryable<TEntity, object>>? include = null,
        bool withDeleted = false
    )
    {
        IQueryable<TEntity> queryable = Query();
        if (withDeleted)
            queryable = queryable.IgnoreQueryFilters();
        if (predicate != null)
            queryable = queryable.Where(predicate);
        return queryable.Any();
    }

    protected async Task SetEntityAsDeleted(
        TEntity entity,
        bool permanent,
        bool isAsync = true,
        CancellationToken cancellationToken = default
    )
    {
        if (!permanent)
        {
            // CheckHasEntityHaveOneToOneRelation(entity); // Bu satir yoruma alindi veya metot içi degistirildi.
            if (isAsync)
                await setEntityAsSoftDeleted(entity, isAsync, cancellationToken);
            else
                setEntityAsSoftDeleted(entity, isAsync).Wait();
        }
        else
            Context.Remove(entity);
    }

    protected async Task SetEntityAsDeleted(
        IEnumerable<TEntity> entities,
        bool permanent,
        bool isAsync = true,
        CancellationToken cancellationToken = default
    )
    {
        foreach (TEntity entity in entities)
            await SetEntityAsDeleted(entity, permanent, isAsync, cancellationToken);
    }

    protected IQueryable<object>? GetRelationLoaderQuery(IQueryable query, Type navigationPropertyType)
    {
        Type queryProviderType = query.Provider.GetType();
        MethodInfo createQueryMethod =
            queryProviderType
                .GetMethods()
                .First(m => m is { Name: nameof(query.Provider.CreateQuery), IsGenericMethod: true })
                ?.MakeGenericMethod(navigationPropertyType)
                ?? throw new InvalidOperationException("CreateQuery<TElement> method is not found in IQueryProvider.");
        var queryProviderQuery = (IQueryable<object>)createQueryMethod.Invoke(query.Provider, parameters: [query.Expression])!;

        if (typeof(IEntityTimestamps).IsAssignableFrom(navigationPropertyType))
        {
            return queryProviderQuery.Where(x => ((IEntityTimestamps)x).IsDeleted == false);
        }
        return queryProviderQuery; // Eger IsDeleted yoksa filtreleme yapma
    }

    // CheckHasEntityHaveOneToOneRelation metodu güncellendi:
    protected void CheckHasEntityHaveOneToOneRelation(TEntity entity)
    {
        string entityTypeName = entity.GetType().Name;

        // "Employee" ve "WorkGroup" için kontrolü tamamen atla
        // Çünkü bu varliklar için 1-1 iliski soft delete'i engellememeli.
        if (entityTypeName == "Employee" || entityTypeName == "WorkGroup")
        {
            return; // Exception firlatmadan metottan çik
        }

        IEnumerable<IForeignKey> foreignKeys = Context.Entry(entity).Metadata.GetForeignKeys();
        IForeignKey? oneToOneForeignKey = foreignKeys.FirstOrDefault(fk =>
            fk.IsUnique && fk.PrincipalKey.Properties.All(pk => Context.Entry(entity).Property(pk.Name).Metadata.IsPrimaryKey())
        );

        if (oneToOneForeignKey != null)
        {
            string relatedEntity = oneToOneForeignKey.PrincipalEntityType.ClrType.Name;
            IReadOnlyList<IProperty> primaryKeyProperties = Context.Entry(entity).Metadata.FindPrimaryKey()!.Properties;
            string primaryKeyNames = string.Join(", ", primaryKeyProperties.Select(prop => prop.Name));

            // Artik burada InvalidOperationException atmiyoruz.
            // Sadece bilgilendirme amaçli bir uyari logu birakilabilir (opsiyonel).
            Console.WriteLine(
                $"BILGI: {entity.GetType().Name} varligi, {relatedEntity} ile birincil anahtar ({primaryKeyNames}) araciligiyla bire bir iliskiye sahiptir. " +
                "Bu kontrol, soft delete islemine izin vermek için devre disi birakilmistir. " +
                "Gelecekte ayni dis anahtarla tekrar bir kayit olustururken potansiyel çakismalari göz önünde bulundurun."
            );
        }
    }

    protected virtual void EditEntityPropertiesToDelete(TEntity entity)
    {
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsDeleted = true;
    }

    protected virtual void EditRelationEntityPropertiesToCascadeSoftDelete(IEntityTimestamps entity)
    {
        entity.ModifiedDate = DateTime.UtcNow;
        entity.IsDeleted = true;
    }

    protected virtual bool IsSoftDeleted(IEntityTimestamps entity)
    {
        return entity.IsDeleted == true;
    }

    private async Task setEntityAsSoftDeleted(
        IEntityTimestamps entity,
        bool isAsync = true,
        CancellationToken cancellationToken = default,
        bool isRoot = true
    )
    {
        if (IsSoftDeleted(entity))
            return;

        // Varligin durumunu Soft Deleted olarak isaretle
        if (isRoot)
        {
            // Sadece ana varlik (TEntity) için EditEntityPropertiesToDelete çagir
            // IEntityTimestamps'tan TEntity'e cast etmek güvenli olmali çünkü TEntity, Entity<TEntityId>'den türemis ve IEntityTimestamps'i uyguluyor olmali.
            EditEntityPropertiesToDelete((TEntity)entity);
        }
        else
        {
            // Iliskili varliklar için EditRelationEntityPropertiesToCascadeSoftDelete çagir
            EditRelationEntityPropertiesToCascadeSoftDelete(entity);
        }

        // Iliskili varliklari bul ve soft delete et (recursive)
        var navigations = Context
            .Entry(entity)
            .Metadata.GetNavigations()
            .Where(x =>
                x is { IsOnDependent: false, ForeignKey.DeleteBehavior: DeleteBehavior.ClientCascade or DeleteBehavior.Cascade }
            )
            .ToList();

        foreach (INavigation? navigation in navigations)
        {
            if (navigation.TargetEntityType.IsOwned())
                continue;
            if (navigation.PropertyInfo == null)
                continue;

            object? navValue = navigation.PropertyInfo.GetValue(entity);

            if (navigation.IsCollection)
            {
                if (navValue == null)
                {
                    IQueryable query = Context.Entry(entity).Collection(navigation.PropertyInfo.Name).Query();

                    if (isAsync)
                    {
                        IQueryable<object>? relationLoaderQuery = GetRelationLoaderQuery(
                            query,
                            navigationPropertyType: navigation.PropertyInfo.PropertyType.GenericTypeArguments[0] // Koleksiyon tipi için dogru tipi al
                        );
                        if (relationLoaderQuery is not null)
                            navValue = await relationLoaderQuery.ToListAsync(cancellationToken);
                    }
                    else
                    {
                        navValue = GetRelationLoaderQuery(query, navigationPropertyType: navigation.PropertyInfo.PropertyType.GenericTypeArguments[0]) // Koleksiyon tipi için dogru tipi al
                            ?.ToList();
                    }

                    if (navValue == null)
                        continue;
                }

                foreach (object navValueItem in (IEnumerable)navValue)
                {
                    if (navValueItem is IEntityTimestamps childEntity) // Sadece IEntityTimestamps uygulayanlari isle
                        await setEntityAsSoftDeleted(childEntity, isAsync, cancellationToken, isRoot: false);
                }
            }
            else // Tekil iliski
            {
                if (navValue == null)
                {
                    IQueryable query = Context.Entry(entity).Reference(navigation.PropertyInfo.Name).Query();

                    if (isAsync)
                    {
                        IQueryable<object>? relationLoaderQuery = GetRelationLoaderQuery(
                            query,
                            navigationPropertyType: navigation.PropertyInfo.PropertyType
                        );
                        if (relationLoaderQuery is not null)
                            navValue = await relationLoaderQuery.FirstOrDefaultAsync(cancellationToken);
                    }
                    else
                    {
                        navValue = GetRelationLoaderQuery(query, navigationPropertyType: navigation.PropertyInfo.PropertyType)
                            ?.FirstOrDefault();
                    }

                    if (navValue == null)
                        continue;
                }

                if (navValue is IEntityTimestamps childEntity) // Sadece IEntityTimestamps uygulayanlari isle
                    await setEntityAsSoftDeleted(childEntity, isAsync, cancellationToken, isRoot: false);
            }
        }

        // Degisikligi EF Core'a bildir
        // Context.Update(entity); yerine Context.Entry(entity).State = EntityState.Modified; daha uygun olabilir
        // Zaten soft delete bayragini ayarladik, simdi durumu Modified yapmaliyiz.
        Context.Entry(entity).State = EntityState.Modified;
    }

    public Task<int> CountAsync(
    Expression<Func<TEntity, bool>>? predicate = null,
    bool withDeleted = false,
    CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> q = Query();
        if (withDeleted) q = q.IgnoreQueryFilters();
        if (predicate != null) q = q.Where(predicate);
        return q.CountAsync(cancellationToken);
    }

}
