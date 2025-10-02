using Application.Features.LoginGroups.Commands.Create;
using Application.Features.LoginGroups.Commands.Update;
using Application.Features.LoginGroups.Queries.GetById;
using AutoMapper;
using ArchForge.Core.Persistence.Models.Dapper;
using Domain.Entities;

namespace Application.Features.LoginGroups.Profiles;
public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<LoginGroupDapperDto, GetByIdLoginGroupResponse>().ReverseMap();
        CreateMap<CreateLoginGroupCommand, LoginGroup>().ReverseMap();
        CreateMap<LoginGroup, UpdateLoginGroupCommand>().ReverseMap();
    }
}

