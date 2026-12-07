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
    public class VehiculeRepository : IVehiculeRepository
    {
        private readonly MyCarsDbContext _dbContext;
        public VehiculeRepository(MyCarsDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void DeleteVehicule(int id)
        {
            var Vehicule = _dbContext.Vehicules.FirstOrDefault(x => x.Id == id);

            if (Vehicule != null)
            {
                _dbContext.Vehicules.Remove(Vehicule);
                _dbContext.SaveChanges();
            }

        }
        public List<Vehicule> GetAllVehicules()
        {
            return _dbContext.Vehicules.ToList();
        }
        public Vehicule GetById(int id)
        {
            var vehicule = _dbContext.Vehicules.Find(id);

            return vehicule;
        }
        public Vehicule InsertVehicule(Vehicule vehicule)
        {
            _dbContext.Add(vehicule);
            _dbContext.SaveChanges();

            return vehicule;
        }
        public List<Vehicule> GetByProprietaireId(int proprietaireId)
        {
            var vehicules = _dbContext
                .Vehicules
                .Where(x => x.ProprietaireId == proprietaireId)
                .ToList();

            return vehicules;
        }

    }
}
