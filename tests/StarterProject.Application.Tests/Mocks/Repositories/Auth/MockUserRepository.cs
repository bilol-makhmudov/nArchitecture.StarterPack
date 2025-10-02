using System.Linq.Expressions;
using Application.Services.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using StarterProject.Application.Tests.Mocks.FakeDatas;

namespace StarterProject.Application.Tests.Mocks.Repositories.Auth;

public class MockUserRepository
{
    private readonly UserFakeData _userFakeData;

    public MockUserRepository(UserFakeData userFakeData)
    {
        _userFakeData = userFakeData;
    }

    public IUserLoginRepository GetUserMockRepository()
    {
        #region GetAsync Mock

        var mockRepo = new Mock<IUserLoginRepository>();
        mockRepo
            .Setup(s =>
                s.GetAsync(
                    It.IsAny<Expression<Func<UserLogin, bool>>>(),
                    It.IsAny<Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
                (
                    Expression<Func<UserLogin, bool>> predicate,
                    Func<IQueryable<UserLogin>, IIncludableQueryable<UserLogin, object>>? include,
                    bool withDeleted,
                    bool enableTracking,
                    CancellationToken cancellationToken
                ) =>
                {
                    UserLogin? user = null;
                    if (predicate != null)
                        user = _userFakeData.Data.Where(predicate.Compile()).FirstOrDefault();
                    return user;
                }
            );

        #endregion GetAsync Mock

        return mockRepo.Object;
    }
}
