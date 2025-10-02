using Application.Features.LoginGroups.Constants;
using Application.Features.LoginGroups.Rules;
using Application.Services.AuthService;
using Application.Services.Repositories;
using AutoMapper;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.Application.Pipelines.Caching;
using ArchForge.Core.Application.Pipelines.Logging;
using ArchForge.Core.Localization.Abstraction;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.LoginGroups.Commands.Update;
public class UpdateLoginGroupCommand : IRequest<UpdatedLoginGroupResponse>, ISecuredRequest, ILoggableRequest, ICacheRemoverRequest
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int LogOutTimeParameter { get; set; }
    public bool? IsActive { get; set; } = true;
    public IEnumerable<int> AssignedAppPermissionIds { get; set; } = [];

    [JsonIgnore]
    public long ModifiedBy { get; set; }

    [JsonIgnore]
    public string? IpAddress { get; set; }

    public string[] AppPermissions => [LoginGroupAppPermissions.Update];

    public bool BypassCache { get; }
    public string? CacheKey => "";
    public string[]? CacheGroupKey => ["GetListLoginGroups", "GetListUserLogins"];

    public class UpdateLoginGroupCommandHandler : IRequestHandler<UpdateLoginGroupCommand, UpdatedLoginGroupResponse>
    {
        private readonly ILoginGroupRepository _loginGroupRepository;
        private readonly IAppPermissionRepository _appPermissionRepository;
        private readonly IMapper _mapper;
        private readonly LoginGroupBusinessRules _loginGroupBusinessRules;
        private readonly ILocalizationService _localizationService;
        private readonly IAuthService _authService;

        public UpdateLoginGroupCommandHandler(ILoginGroupRepository loginGroupRepository, IMapper mapper, LoginGroupBusinessRules loginGroupBusinessRules, ILocalizationService localizationService, IAppPermissionRepository appPermissionRepository, IAuthService authService)
        {
            _loginGroupRepository = loginGroupRepository;
            _mapper = mapper;
            _loginGroupBusinessRules = loginGroupBusinessRules;
            _localizationService = localizationService;
            _appPermissionRepository = appPermissionRepository;
            _authService = authService;
        }

        public async Task<UpdatedLoginGroupResponse> Handle(UpdateLoginGroupCommand request, CancellationToken cancellationToken)
        {
            LoginGroup? loginGroupToUpdate = await _loginGroupRepository.GetAsync(
                   predicate: u => u.Id == request.Id,
                   include: q => q.Include(x => x.LoginGroupAppPermissions)
                   .Include(x => x.UserLoginGroups),
                   cancellationToken: cancellationToken);

            loginGroupToUpdate = _mapper.Map(request, loginGroupToUpdate);
            await _loginGroupBusinessRules.LoginGroupShouldBeExistsWhenSelected(loginGroupToUpdate);
            await _loginGroupBusinessRules.LoginGroupNameShouldNotExistsWhenUpdate(loginGroupToUpdate!.Id, loginGroupToUpdate.NameCode!);
            await _loginGroupBusinessRules.AppPermissionIdsShouldExistWhenSelected(request.AssignedAppPermissionIds);

            #region AppPermissions
            var requestedAppPermissionIds = request.AssignedAppPermissionIds.ToHashSet();
            var nonSelectableAppPermissionIds = (await _appPermissionRepository
                .GetAllListAsync(p => p.IsSelectable == false))
                .Select(s => s.Id)
                .ToHashSet();

            if (request.AssignedAppPermissionIds.Any())
                requestedAppPermissionIds.UnionWith(new[] { 1 });//inter

            requestedAppPermissionIds.UnionWith(nonSelectableAppPermissionIds);
            var existingPermissions = loginGroupToUpdate.LoginGroupAppPermissions ?? [];
            foreach (var perm in existingPermissions)
            {
                if (!requestedAppPermissionIds.Contains(perm.AppPermissionId))
                {
                    perm.IsDeleted = true;
                    perm.IsActive = false;
                    perm.ModifiedBy = request.ModifiedBy;
                }
                else
                {
                    perm.IsDeleted = false;
                    perm.IsActive = true;
                    perm.ModifiedBy = request.ModifiedBy;
                }
            }

            var existingPermissionIds = existingPermissions.Select(x => x.AppPermissionId).ToHashSet();
            var toAdd = requestedAppPermissionIds.Except(existingPermissionIds);

            foreach (var newId in toAdd)
            {
                existingPermissions.Add(new LoginGroupAppPermission
                {
                    AppPermissionId = newId,
                    IsDeleted = false,
                    IsActive = true,
                    ModifiedBy = request.ModifiedBy
                });
            }

            loginGroupToUpdate.LoginGroupAppPermissions = existingPermissions;
            #endregion

            LoginGroup updatedLoginGroup = await _loginGroupRepository.UpdateAsync(loginGroupToUpdate);

            #region RevokeRefreshTokens
            if(request.IsActive == false || !existingPermissionIds.SetEquals(requestedAppPermissionIds))
            {
                List<long> userLoginIds = loginGroupToUpdate.UserLoginGroups.Select(l => l.UserLoginId).ToList();
                await _authService.RevokeRefreshTokensByUserLoginIds(userLoginIds: userLoginIds, ipAddress: request.IpAddress, reason: $"LoginGroupId: {loginGroupToUpdate.Id} was updated");
            }
            #endregion

            var message = await _localizationService.GetLocalizedAsync(LoginGroupsMessages.TransactionCompletedSuccessfully, LoginGroupsMessages.SectionName);

            return new UpdatedLoginGroupResponse { Success = true, Message = message };
        }
    }
}
