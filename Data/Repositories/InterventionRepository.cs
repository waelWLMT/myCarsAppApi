using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;
using Data.DataBase;
using Data.IRepositories;

namespace Data.Repositories
{
    public class InterventionRepository : IInterventionRepository
    {
        private readonly MyCarsDbContext _dbContext;
        public InterventionRepository(MyCarsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void DeleteIntervention(int id)
        {
            var Intervention = _dbContext.Interventions.FirstOrDefault(x => x.Id == id);

            if (Intervention != null)
            {
                _dbContext.Interventions.Remove(Intervention);
                _dbContext.SaveChanges();
            }

        }
        public List<Intervention> GetAllInterventions()
        {
            return _dbContext.Interventions.ToList();
        }       
        public Intervention GetById(int id)
        {
            var intervention = _dbContext.Interventions.Find(id);

            return intervention;
        }
        public Intervention InsertIntervention(Intervention intervention)
        {
            _dbContext.Add(intervention);
            _dbContext.SaveChanges();

            return intervention;
        }

        public Intervention UpdateIntervention(Intervention intervention, int id)
        {
            var interventionToUpdate = _dbContext.Interventions.FirstOrDefault(y => y.Id == id);

            if (interventionToUpdate != null) {

                interventionToUpdate.Titre = intervention.Titre;
                interventionToUpdate.TypeIntervention = intervention.TypeIntervention;
                interventionToUpdate.Vehicule = intervention.Vehicule;
                interventionToUpdate.VehiculeId = intervention.VehiculeId;
                interventionToUpdate.Date = intervention.Date;
                interventionToUpdate.Commentaire = intervention.Commentaire;

                _dbContext.SaveChanges();
                return interventionToUpdate;           

            }

            throw new Exception("Intervention not found");

        }

    }
}
