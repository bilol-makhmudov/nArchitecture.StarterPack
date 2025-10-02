using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;
public interface ILoginGroupRepository : IAsyncRepository<LoginGroup, int>, IRepository<LoginGroup, int> { }
