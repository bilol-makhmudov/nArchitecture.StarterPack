using Application.Features.LoginGroups.Constants;
using Application.Services.Repositories.Dapper;
using AutoMapper;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.Application.Pipelines.Caching;
using ArchForge.Core.Persistence.Models.Dapper;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.LoginGroups.Queries.GetList;
public class GetListLoginGroupQuery : IRequest<IEnumerable<LoginGroupDapperDto>>, ISecuredRequest, ICachableRequest
{
    [JsonIgnore]
    public int ApplicationId { get; set; } = 1;

    public bool? IsActive { get; set; }

    public string[] AppPermissions => [LoginGroupAppPermissions.List, LoginGroupAppPermissions.Read];

    public bool BypassCache { get; }
    public string CacheKey => $"GetListLoginGroups({IsActive})";
    public string CacheGroupKey => "GetListLoginGroups";
    public TimeSpan? SlidingExpiration { get; }

    public GetListLoginGroupQuery(bool? isActive)
    {
        IsActive = isActive;
        ApplicationId = 1;
    }

    public class GetListLoginGroupQueryHandler : IRequestHandler<GetListLoginGroupQuery, IEnumerable<LoginGroupDapperDto>>
    {
        private readonly ILoginGroupDapperRepository _loginGroupDapperRepository;
        private readonly IMapper _mapper;

        public GetListLoginGroupQueryHandler(ILoginGroupDapperRepository loginGroupDapperRepository, IMapper mapper)
        {
            _loginGroupDapperRepository = loginGroupDapperRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LoginGroupDapperDto>> Handle(GetListLoginGroupQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<LoginGroupDapperDto> response = await _loginGroupDapperRepository.GetListAsync(isActive: request.IsActive);


            return response;
        }
    }
}
