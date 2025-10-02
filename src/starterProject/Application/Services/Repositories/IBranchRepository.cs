using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;

namespace Application.Services.Repositories;
public interface IBranchRepository : IAsyncRepository<Branch, byte>, IRepository<Branch, byte> { }

