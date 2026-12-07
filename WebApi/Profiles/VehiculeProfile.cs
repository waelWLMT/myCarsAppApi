using AutoMapper;
using Core.Dtos;
using Core.Models;

namespace WebApi.Profiles
{
    public class VehiculeProfile : Profile
    {
        public VehiculeProfile()
        {
            CreateMap<Vehicule, VehiculeReadDto>();
            CreateMap<VehiculeCreateDto, Vehicule>();
        }
    }
}
