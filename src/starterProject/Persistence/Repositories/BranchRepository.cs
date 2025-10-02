using Application.Services.Repositories;
using ArchForge.Core.Persistence.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories;
public class BranchRepository : EfRepositoryBase<Branch, byte, BaseDbContext>, IBranchRepository
{
    public BranchRepository(BaseDbContext context) : base(context) { }
}

