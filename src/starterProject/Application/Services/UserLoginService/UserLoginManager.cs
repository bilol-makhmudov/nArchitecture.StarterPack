using Application.Features.Users.Rules;
using Application.Services.Repositories;
using ArchForge.Core.Persistence.Paging;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Services.UsersService;

public class UserLoginManager : IUserLoginService
{
    private readonly IUserLoginRepository _userRepository;
    private readonly UserBusinessRules _userBusinessRules;

    public UserLoginManager(IUserLoginRepository userRepository, UserBusinessRules userBusinessRules)
    {
        _userRepository = userRepository;
        _userBusinessRules = userBusinessRules;
    }

    public async Task<UserLogin?> GetAsync(
        Expression<Func<UserLogin, bool>> predicate,
        Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        UserLogin? user = await _userRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return user;
    }

    public async Task<IPaginate<UserLogin>?> GetListAsync(
        Expression<Func<UserLogin, bool>>? predicate = null,
        Func<IQueryable<UserLogin>, IOrderedQueryable<UserLogin>>? orderBy = null,
        Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    )
    {
        IPaginate<UserLogin> userList = await _userRepository.GetListAsync(
            predicate,
            orderBy,
            include,
            index,
            size,
            withDeleted,
            enableTracking,
            cancellationToken
        );
        return userList;
    }

    public async Task<UserLogin> AddAsync(UserLogin user)
    {
        await _userBusinessRules.UserEmailShouldNotExistsWhenInsert(user.Email);

        UserLogin addedUser = await _userRepository.AddAsync(user);

        return addedUser;
    }

    public async Task<UserLogin> UpdateAsync(UserLogin user)
    {
        await _userBusinessRules.UserEmailShouldNotExistsWhenUpdate(user.Id, user.Email);

        UserLogin updatedUser = await _userRepository.UpdateAsync(user);

        return updatedUser;
    }

    public async Task<UserLogin> DeleteAsync(UserLogin user, bool permanent = false)
    {
        UserLogin deletedUser = await _userRepository.DeleteAsync(user);

        return deletedUser;
    }
}
