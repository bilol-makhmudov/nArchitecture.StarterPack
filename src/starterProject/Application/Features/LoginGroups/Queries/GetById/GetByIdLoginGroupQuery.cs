using Application.Features.LoginGroups.Constants;
using Application.Features.LoginGroups.Rules;
using Application.Services.Repositories.Dapper;
using AutoMapper;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.Persistence.Models.Dapper;
using MediatR;

namespace Application.Features.LoginGroups.Queries.GetById;
public class GetByIdLoginGroupQuery : IRequest<GetByIdLoginGroupResponse>, ISecuredRequest
{
    public int Id { get; set; }

    public string[] AppPermissions => [LoginGroupAppPermissions.Read];

    public class GetByIdLoginGroupQueryHandler : IRequestHandler<GetByIdLoginGroupQuery, GetByIdLoginGroupResponse>
    {
        private readonly ILoginGroupDapperRepository _loginGroupDapperRepository;
        private readonly IAppPermissionDapperRepository _appPermissionDapperRepository;
        private readonly LoginGroupBusinessRules _loginGroupBusinessRules;
        private readonly IMapper _mapper;

        public GetByIdLoginGroupQueryHandler(ILoginGroupDapperRepository loginGroupDapperRepository, IAppPermissionDapperRepository appPermissionDapperRepository, LoginGroupBusinessRules loginGroupBusinessRules, IMapper mapper)
        {
            _loginGroupDapperRepository = loginGroupDapperRepository;
            _appPermissionDapperRepository = appPermissionDapperRepository;
            _loginGroupBusinessRules = loginGroupBusinessRules;
            _mapper = mapper;
        }

        public async Task<GetByIdLoginGroupResponse> Handle(GetByIdLoginGroupQuery request, CancellationToken cancellationToken)
        {
            LoginGroupDapperDto? loginGroup = await _loginGroupDapperRepository.GetByIdAsync(request.Id);
            await _loginGroupBusinessRules.LoginGroupDapperShouldBeExistWhenSelected(loginGroup);

            IEnumerable<int> assignedAppPermissionIds = await _appPermissionDapperRepository.GetIdsByLoginGroupId(request.Id);

            GetByIdLoginGroupResponse response = _mapper.Map<GetByIdLoginGroupResponse>(loginGroup);
            response.AssignedAppPermissionIds = assignedAppPermissionIds;

            return response!;
        }
    }
}
