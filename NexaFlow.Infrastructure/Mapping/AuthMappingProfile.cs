using AutoMapper;
using NexaFlow.Core.DTOs.Auth;
using NexaFlow.Core.Entities;

namespace NexaFlow.Infrastructure.Mapping
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<User, UserInfoDto>()
                .ForMember(dest => dest.TenantName, opt => opt.MapFrom(src => src.Tenant != null ? src.Tenant.Name : string.Empty));
        }
    }
}
