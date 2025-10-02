using Domain.Entities;
using ArchForge.Core.Persistence.Repositories;

namespace Application.Services.Repositories;

public interface IOtpAuthenticatorRepository : IAsyncRepository<OtpAuthenticator, long>, IRepository<OtpAuthenticator, long> { }
