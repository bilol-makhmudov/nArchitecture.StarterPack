using Application.Features.LoginGroups.Constants;
using Application.Features.LoginGroups.Rules;
using Application.Services.AuthService;
using Application.Services.Repositories;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.Application.Pipelines.Caching;
using ArchForge.Core.Localization.Abstraction;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace Application.Features.LoginGroups.Commands.Delete;
public class DeleteLoginGroupCommand : IRequest<DeletedLoginGroupResponse>, ISecuredRequest, ICacheRemoverRequest
{
    public int Id { get; set; }

    [JsonIgnore]
    public long ModifiedBy { get; set; }

    [JsonIgnore]
    public string? IpAddress { get; set; }

    public string[] AppPermissions => [LoginGroupAppPermissions.Delete];

    public bool BypassCache { get; }
    public string? CacheKey => "";
    public string[]? CacheGroupKey => ["GetListLoginGroups", "GetListUserLogins"];

    public class DeleteLoginGroupCommandHandler : IRequestHandler<DeleteLoginGroupCommand, DeletedLoginGroupResponse>
    {
        private readonly ILoginGroupRepository _loginGroupRepository;
        private readonly LoginGroupBusinessRules _loginGroupBusinessRules;
        private readonly ILocalizationService _localizationService;
        private readonly IAuthService _authService;

        public DeleteLoginGroupCommandHandler(ILoginGroupRepository loginGroupRepository, LoginGroupBusinessRules loginGroupBusinessRules, ILocalizationService localizationService, IAuthService authService)
        {
            _loginGroupRepository = loginGroupRepository;
            _loginGroupBusinessRules = loginGroupBusinessRules;
            _localizationService = localizationService;
            _authService = authService;
        }

        public async Task<DeletedLoginGroupResponse> Handle(DeleteLoginGroupCommand request, CancellationToken cancellationToken)
        {
           LoginGroup? loginGroupToDelete = await _loginGroupRepository.GetAsync(
               predicate: u => u.Id == request.Id,
               include: q => q.Include(p => p.LoginGroupAppPermissions)
                            .Include(p => p.UserLoginGroups),
               cancellationToken: cancellationToken);

            await _loginGroupBusinessRules.LoginGroupShouldBeExistsWhenSelected(loginGroupToDelete);

            loginGroupToDelete!.ModifiedBy = request.ModifiedBy;
            LoginGroup deletedLoginGroup = await _loginGroupRepository.DeleteAsync(loginGroupToDelete!, false, cancellationToken: cancellationToken);

            #region RevokeRefreshTokens
            List<long> userLoginIds = loginGroupToDelete!.UserLoginGroups.Select(l => l.UserLoginId).ToList();
            await _authService.RevokeRefreshTokensByUserLoginIds(userLoginIds: userLoginIds, ipAddress: request.IpAddress, reason: $"LoginGroupId: {loginGroupToDelete.Id} was deleted");
            #endregion

            var message = await _localizationService.GetLocalizedAsync(LoginGroupsMessages.TransactionCompletedSuccessfully, LoginGroupsMessages.SectionName);

            return new DeletedLoginGroupResponse { Success = true, Message = message };
        }
    }
}
