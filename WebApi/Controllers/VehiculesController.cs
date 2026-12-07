using AutoMapper;
using BLL.IServices;
using Core.Dtos;
using Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculesController : ControllerBase
    {
        private readonly IVehiculeService _vehiculeService;
        private readonly IMapper _mapper;
        public VehiculesController(IVehiculeService vehiculeService, IMapper mapper)
        {
            _vehiculeService = vehiculeService;
            _mapper = mapper;
        }

        [HttpGet]
        public List<VehiculeReadDto> GetAllVehicules()
        {

            var vehicule = _vehiculeService.GetAllVehicules();

            var result = _mapper.Map<List<VehiculeReadDto>>(vehicule);

            return result;
        }
      
        [HttpGet]
        public VehiculeReadDto GetVehiculeById(int id)
        {

            var vehicule = _vehiculeService.GetVehiculeById(id);
            var result = _mapper.Map<VehiculeReadDto>(vehicule);

            return result;

        }

        [HttpPost]
        public VehiculeReadDto AddVehicule(VehiculeCreateDto vehiculeCreateDto)
        {

            var vehicule = _mapper.Map<Vehicule>(vehiculeCreateDto);

            vehicule = _vehiculeService.AddVehicule(vehicule);

            var result = _mapper.Map<VehiculeReadDto>(vehicule);

            return result;

        }

        [HttpDelete]
        public void DeleteVehicule(int id)
        {
            _vehiculeService.DeleteVehicule(id);
        }

    }
}
