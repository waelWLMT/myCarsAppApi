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
    public class InterventionsController : ControllerBase
    {
        private readonly IInterventionService _interventionService;
        private readonly IMapper _mapper;
        public InterventionsController(IInterventionService InterventionService, IMapper mapper)
        {
            _interventionService = InterventionService;
            _mapper = mapper;
        }

        [HttpGet]
        public List<InterventionReadDto> GetAllInterventions()
        {

            var Interventions = _interventionService.GetAllIntervention();

            var result = _mapper.Map<List<InterventionReadDto>>(Interventions);

            return result;
        }
        
        [HttpGet]
        public InterventionReadDto GetInterventionById(int id)
        {

            var Intervention = _interventionService.GetInterventionById(id);
            var result = _mapper.Map<InterventionReadDto>(Intervention);

            return result;

        }

        [HttpPost]
        public InterventionReadDto AddIntervention(InterventionCreateDto InterventionCreatedto)
        {

            var Intervention = _mapper.Map<Intervention>(InterventionCreatedto);

            Intervention = _interventionService.AddIntervention(Intervention);

            var result = _mapper.Map<InterventionReadDto>(Intervention);

            return result;

        }

        [HttpDelete]
        public void DeleteIntervention(int id)
        {
            _interventionService.DeleteIntervention(id);
        }

    }
}
