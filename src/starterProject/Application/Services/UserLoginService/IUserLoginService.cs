using ArchForge.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.UsersService;

public interface IUserLoginService
{
    Task<UserLogin?> GetAsync(
        Expression<Func<UserLogin, bool>> predicate,
        Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );

    Task<IPaginate<UserLogin>?> GetListAsync(
        Expression<Func<UserLogin, bool>>? predicate = null,
        Func<IQueryable<UserLogin>, IOrderedQueryable<UserLogin>>? orderBy = null,
        Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );

    Task<UserLogin> AddAsync(UserLogin user);
    Task<UserLogin> UpdateAsync(UserLogin user);
    Task<UserLogin> DeleteAsync(UserLogin user, bool permanent = false);
}
