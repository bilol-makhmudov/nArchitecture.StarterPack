using Application.Features.Users.Commands.Create;
using Application.Features.Users.Commands.Delete;
using Application.Features.Users.Commands.Update;
using Application.Features.Users.Commands.UpdateFromAuth;
using Application.Features.Users.Queries.GetById;
using Application.Features.Users.Queries.GetList;
using AutoMapper;
using Domain.Entities;
using ArchForge.Core.Application.Responses;
using ArchForge.Core.Persistence.Paging;

namespace Application.Features.Users.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<UserLogin, CreateUserCommand>().ReverseMap();
        CreateMap<UserLogin, CreatedUserResponse>().ReverseMap();
        CreateMap<UserLogin, UpdateUserCommand>().ReverseMap();
        CreateMap<UserLogin, UpdatedUserResponse>().ReverseMap();
        CreateMap<UserLogin, UpdateUserFromAuthCommand>().ReverseMap();
        CreateMap<UserLogin, UpdatedUserFromAuthResponse>().ReverseMap();
        CreateMap<UserLogin, DeleteUserCommand>().ReverseMap();
        CreateMap<UserLogin, DeletedUserResponse>().ReverseMap();
        CreateMap<UserLogin, GetByIdUserResponse>().ReverseMap();
        CreateMap<UserLogin, GetListUserListItemDto>().ReverseMap();
        CreateMap<IPaginate<UserLogin>, GetListResponse<GetListUserListItemDto>>().ReverseMap();
    }
}
