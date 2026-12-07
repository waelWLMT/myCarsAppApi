using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.IServices;
using Core.Models;
using Data.IRepositories;
using Data.Repositories;

namespace BLL.Sercices
{
    public class VehiculeService : IVehiculeService
    {
        private readonly IVehiculeRepository _vehiculeRepository;

        public VehiculeService(IVehiculeRepository vehiculeRepository)
        {
            _vehiculeRepository = vehiculeRepository;
        }
        public Vehicule AddVehicule(Vehicule vehicule)
        {
            return _vehiculeRepository.InsertVehicule(vehicule);
        }
        public void DeleteVehicule(int id)
        {
            _vehiculeRepository.DeleteVehicule(id);
        }
        public List<Vehicule> GetAllVehicules()
        {
            return _vehiculeRepository.GetAllVehicules();
        }
        public List<Vehicule> GetAllVehiculesByUserId(int proprietaireId)
        {
            return _vehiculeRepository.GetByProprietaireId(proprietaireId);
        }
        public Vehicule GetVehiculeById(int id)
        {
            return _vehiculeRepository.GetById(id);
        }
    }
}
