using Application.Features.LoginGroups.Constants;
using Application.Services.Repositories;
using Application.Services.Repositories.Dapper;
using ArchForge.Core.Application.Rules;
using ArchForge.Core.CrossCuttingConcerns.Exception.Types;
using ArchForge.Core.Localization.Abstraction;
using ArchForge.Core.Persistence.Models.Dapper;
using Domain.Entities;

namespace Application.Features.LoginGroups.Rules;
public class LoginGroupBusinessRules : BaseBusinessRules
{
    private readonly ILocalizationService _localizationService;
    private readonly ILoginGroupRepository _loginGroupRepository;
    private readonly IAppPermissionRepository _appPermissionRepository;
    private readonly ILoginGroupDapperRepository _loginGroupDapperRepository;
    public LoginGroupBusinessRules(ILocalizationService localizationService, ILoginGroupRepository loginGroupRepository,
IAppPermissionRepository appPermissionRepository, ILoginGroupDapperRepository loginGroupDapperRepository)
    {
        _localizationService = localizationService;
        _loginGroupRepository = loginGroupRepository;
        _appPermissionRepository = appPermissionRepository;
        _loginGroupDapperRepository = loginGroupDapperRepository;
    }

    private async Task throwBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, LoginGroupsMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task LoginGroupShouldBeExistsWhenSelected(LoginGroup? LoginGroup)
    {
        if (LoginGroup == null)
            await throwBusinessException(LoginGroupsMessages.LoginGroupDontExists);
    }

    public async Task LoginGroupIdShouldBeExistsWhenSelected(int id)
    {
        bool doesExist = await _loginGroupRepository.AnyAsync(predicate: u => u.Id == id);
        if (!doesExist)
            await throwBusinessException(LoginGroupsMessages.LoginGroupDontExists);
    }

    public async Task LoginGroupNameShouldNotExistsWhenInsert(string nameCode)
    {
        bool doesExists = await _loginGroupRepository.AnyAsync(predicate: u => u.NameCode == nameCode);
        if (doesExists)
            await throwBusinessException(LoginGroupsMessages.LoginGroupNameAlreadyExists);
    }

    public async Task LoginGroupNameShouldNotExistsWhenUpdate(int id, string nameCode)
    {
        bool doesExists = await _loginGroupRepository.AnyAsync(predicate: u => u.Id != id && u.NameCode == nameCode);
        if (doesExists)
            await throwBusinessException(LoginGroupsMessages.LoginGroupNameAlreadyExists);
    }

    public async Task LoginGroupDapperShouldBeExistWhenSelected(LoginGroupDapperDto? loginGroupDapperDto)
    {
        if (loginGroupDapperDto == null)
            await throwBusinessException(LoginGroupsMessages.LoginGroupDontExists);
    }

    public async Task AppPermissionIdsShouldExistWhenSelected(IEnumerable<int> ids)
    {
        if (ids == null || !ids.Any())
            return;

        foreach (int id in ids)
        {
            bool exists = await _appPermissionRepository.AnyAsync(predicate: p => p.Id == id);
            if (!exists)
            {
                await throwBusinessException(LoginGroupsMessages.AppPermissionDontExists);
            }
        }
    }
}
