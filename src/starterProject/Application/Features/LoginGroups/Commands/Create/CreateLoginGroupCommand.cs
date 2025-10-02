using Application.Features.LoginGroups.Constants;
using Application.Features.LoginGroups.Rules;
using Application.Services.Repositories;
using AutoMapper;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.Application.Pipelines.Caching;
using ArchForge.Core.Application.Pipelines.Logging;
using ArchForge.Core.Localization.Abstraction;
using Domain.Entities;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.Features.LoginGroups.Commands.Create;
public class CreateLoginGroupCommand : IRequest<CreatedLoginGroupResponse>, ISecuredRequest, ILoggableRequest, ICacheRemoverRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int LogOutTimeParameter { get; set; }
    public bool? IsActive { get; set; } = true;
    public IEnumerable<int> AssignedAppPermissionIds { get; set; } = [];

    [JsonIgnore]
    public long ModifiedBy { get; set; }

    public string[] AppPermissions => [LoginGroupAppPermissions.Create];

    public bool BypassCache { get; }
    public string? CacheKey => "";
    public string[]? CacheGroupKey => ["GetListLoginGroups", "GetListUserLogins"];

    public class CreateLoginGroupCommandHandler : IRequestHandler<CreateLoginGroupCommand, CreatedLoginGroupResponse>
    {
        private readonly ILoginGroupRepository _loginGroupRepository;
        private readonly IAppPermissionRepository _appPermissionRepository;
        private readonly IMapper _mapper;
        private readonly LoginGroupBusinessRules _loginGroupBusinessRules;
        private readonly ILocalizationService _localizationService;

        public CreateLoginGroupCommandHandler(ILoginGroupRepository loginGroupRepository, IAppPermissionRepository appPermissionRepository, IMapper mapper, LoginGroupBusinessRules loginGroupBusinessRules, ILocalizationService localizationService)
        {
            _loginGroupRepository = loginGroupRepository;
            _appPermissionRepository = appPermissionRepository;
            _mapper = mapper;
            _loginGroupBusinessRules = loginGroupBusinessRules;
            _localizationService = localizationService;
        }

        public async Task<CreatedLoginGroupResponse> Handle(CreateLoginGroupCommand request, CancellationToken cancellationToken)
        {
            LoginGroup loginGroupToCreate = _mapper.Map<LoginGroup>(request);
            await _loginGroupBusinessRules.LoginGroupNameShouldNotExistsWhenInsert(loginGroupToCreate.NameCode!);
            await _loginGroupBusinessRules.AppPermissionIdsShouldExistWhenSelected(request.AssignedAppPermissionIds);

            var loginGroupAppPermissions = new List<LoginGroupAppPermission>();
            var nonSelectableAppPermissions = await _appPermissionRepository.GetAllListAsync(p => p.IsSelectable == false);
            loginGroupAppPermissions.AddRange(nonSelectableAppPermissions.Select(s => new LoginGroupAppPermission { AppPermissionId = s.Id }).ToList());

            if (request.AssignedAppPermissionIds.Any())
            {
                var assigneds = request.AssignedAppPermissionIds.Select(s => new LoginGroupAppPermission { AppPermissionId = s, ModifiedBy = request.ModifiedBy }).ToList();
                assigneds.Add(new LoginGroupAppPermission { AppPermissionId = 1, ModifiedBy = request.ModifiedBy }); //inter
                loginGroupAppPermissions.AddRange(assigneds);
            }

            loginGroupAppPermissions = loginGroupAppPermissions.DistinctBy(d => d.AppPermissionId).ToList();

            loginGroupToCreate.LoginGroupAppPermissions = loginGroupAppPermissions;
            loginGroupToCreate.ModifiedBy = request.ModifiedBy;

            LoginGroup createdLoginGroup = await _loginGroupRepository.AddAsync(loginGroupToCreate);
            
            var message = await _localizationService.GetLocalizedAsync(LoginGroupsMessages.TransactionCompletedSuccessfully, LoginGroupsMessages.SectionName);

            return new CreatedLoginGroupResponse { Success = true, Message = message };
        }
    }
}
