using AutoMapper;
using LozCorps.DTOs;
using LozCorps.Models;

namespace LozCorps.Mapping
{
    public class GuardProfile : AutoMapper.Profile
    {
        public GuardProfile()
        {
            CreateMap<Guard, GuardDto>();
            CreateMap<CreateGuardDto, Guard>()
                .ForMember(d => d.Id, opt => opt.Ignore());
            CreateMap<UpdateGuardDto, Guard>()
                .ForMember(d => d.Id, opt => opt.Ignore());
        }
    }
}
