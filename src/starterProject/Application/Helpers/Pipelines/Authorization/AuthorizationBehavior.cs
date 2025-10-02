using Application.Features.UserLogins.Queries.GetUserInfo;
using Application.Services.Repositories.Dapper;
using ArchForge.Core.Application.Pipelines.Authorization;
using ArchForge.Core.CrossCuttingConcerns.Exception.Types;
using ArchForge.Core.Security.Extensions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace Application.Helpers.Pipelines.Authorization;
public class AuthorizationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>, ISecuredRequest
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDistributedCache _cache;
    private readonly IUserLoginDapperRepository _userLoginDapperRepository;
    public AuthorizationBehavior(IHttpContextAccessor httpContextAccessor, IDistributedCache cache, IUserLoginDapperRepository userLoginDapperRepository)
    {
        _httpContextAccessor = httpContextAccessor;
        _cache = cache;
        _userLoginDapperRepository = userLoginDapperRepository;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        if (_httpContextAccessor.HttpContext is null)
            throw new AuthorizationException("You are not authenticated.");

        if (!_httpContextAccessor.HttpContext.User.Claims.Any())
            throw new AuthorizationException("You are not authenticated.");

        if (request.AppPermissions.Any())
        {
            List<string?> userPermissions = [];
            List<string?> userLoginGroups = [];
            List<byte> authorizedBranches = [];

            var currentUserId = Convert.ToInt64(_httpContextAccessor.HttpContext.User.GetIdClaim());
            var cacheKey = $"GetUserLogins({currentUserId})";
            byte[]? cachedResponse = await _cache.GetAsync(cacheKey, cancellationToken);
            if (cachedResponse != null)
            {
                var data = JsonSerializer.Deserialize<GetUserInfoResponse>(Encoding.Default.GetString(cachedResponse))!;
                userPermissions = data?.Permissions.Select(x => x.Name).ToList() ?? [];
                userLoginGroups = data?.LoginGroups.Select(x => x.Name).ToList() ?? [];
                authorizedBranches = data?.AuthorizedBranches ?? [];
            }
            else
            {
                var user = await _userLoginDapperRepository.GetByIdAsync(currentUserId, withPermissions: true, withLoginGroups: true, withAuthorizedBranches: true);

                userPermissions = user?.Permissions.Select(x => x.Name).ToList() ?? [];
                userLoginGroups = user?.LoginGroups.Select(x => x.Name).ToList() ?? [];
                authorizedBranches = user?.AuthorizedBranches ?? [];
            }

            if (userLoginGroups.Contains("SystemGod"))
            {
                byte? requestedBranchId = null;
                if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Branchid", out var branchIdHeaderValue))
                {
                    if (byte.TryParse(branchIdHeaderValue, out byte parsedBranchId))
                    {
                        requestedBranchId = parsedBranchId;
                        if(requestedBranchId.HasValue)
                        {
                            if (request is IBranchSecuredRequest branchSecuredRequest)
                            {
                                PropertyInfo? requestBranchIdProperty = typeof(TRequest).GetProperty("BranchId");
                                if (requestBranchIdProperty != null)
                                    requestBranchIdProperty.SetValue(request, requestedBranchId);
                            }
                        }
                    }
                }

                TResponse godResponse = await next();
                return godResponse;
            }

            if (request is IBranchSecuredRequest branchRequest)
            {
                byte? requestedBranchId = null;
                if (_httpContextAccessor.HttpContext.Request.Headers.TryGetValue("Branchid", out var branchIdHeaderValue))
                {
                    if (byte.TryParse(branchIdHeaderValue, out byte parsedBranchId))
                    {
                        requestedBranchId = parsedBranchId;
                    }
                }

                if (!requestedBranchId.HasValue)
                {
                    throw new AuthorizationException("BranchId header is required for this operation.");
                }
                else
                {
                    PropertyInfo? requestBranchIdProperty = typeof(TRequest).GetProperty("BranchId");
                    if (requestBranchIdProperty != null)
                        requestBranchIdProperty.SetValue(request, requestedBranchId);

                    bool hasBranchAccess = authorizedBranches.Contains(requestedBranchId.Value);

                    if (!hasBranchAccess)
                        throw new AuthorizationException("You are not authorized for this branch.");
                }
            }


            long? getUserInfoRequestId = null;
            if (typeof(TResponse) == typeof(GetUserInfoResponse))
            {
                PropertyInfo? getUserInfoRequestIdProperty = typeof(TRequest).GetProperty("Id");
                if (getUserInfoRequestIdProperty != null && getUserInfoRequestIdProperty.PropertyType == typeof(long))
                    getUserInfoRequestId = (long?)getUserInfoRequestIdProperty.GetValue(request);
            }

            bool isMatched = userPermissions.Any(permission => request.AppPermissions.Contains(permission));

            if (!isMatched)
                if (getUserInfoRequestId.HasValue)
                    isMatched = currentUserId == getUserInfoRequestId.Value;


            if (!isMatched)
                throw new AuthorizationException("You are not authorized.");
        }

        TResponse response = await next();
        return response;
    }
}
