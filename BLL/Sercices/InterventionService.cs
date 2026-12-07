using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.IServices;
using Core.Models;
using Data.IRepositories;

namespace BLL.Sercices
{
    public class InterventionService : IInterventionService
    {
        private readonly IInterventionRepository _interventionRepository;

        public InterventionService(IInterventionRepository interventionRepository)
        {
            _interventionRepository = interventionRepository;
        }
        public Intervention AddIntervention(Intervention intervention)
        {
            return _interventionRepository.InsertIntervention(intervention);
        }

        public void DeleteIntervention(int id)
        {
            _interventionRepository.DeleteIntervention(id);
        }

        public List<Intervention> GetAllIntervention()
        {
            return _interventionRepository.GetAllInterventions();
        }

        public Intervention GetInterventionById(int id)
        {
            return _interventionRepository.GetById(id);
        }

        public Intervention GetInterventionByIdVehicule(int vehiculeId)
        {
            return _interventionRepository.GetAllInterventions().FirstOrDefault(x => x.VehiculeId == vehiculeId);
        }

        public Intervention UpdateIntervention(Intervention intervention, int id)
        {
            return _interventionRepository.UpdateIntervention(intervention, id);
        }
    }
}
