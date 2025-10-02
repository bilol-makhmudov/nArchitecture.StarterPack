using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;

public interface IUserLoginRepository : IAsyncRepository<UserLogin, long>, IRepository<UserLogin, long> { }
