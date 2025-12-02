using AutoMapper;
using IdentityApi.Dto.Response;
using IdentityApi.Entities;

namespace IdentityApi.Services.Profiles
{
    public class MenuProfile : Profile
    {
        public MenuProfile()
        {
            CreateMap<Menu, MenuResponseDto>();
        }
    }
}
