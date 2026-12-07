using AutoMapper;
using Core.Dtos;
using Core.Models;

namespace WebApi.Profiles
{
    public class InterventionProfile : Profile
    {
        public InterventionProfile()
        {
            CreateMap<Intervention, InterventionReadDto>();
            CreateMap<InterventionCreateDto, Intervention>();
        }
    }
}
