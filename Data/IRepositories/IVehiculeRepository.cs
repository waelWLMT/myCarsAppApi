using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Data.IRepositories
{
    public interface IVehiculeRepository
    {
        List<Vehicule> GetAllVehicules();
        Vehicule GetById(int Id);
        Vehicule InsertVehicule(Vehicule vehicule);
        void DeleteVehicule(int Id);
        List<Vehicule> GetByProprietaireId(int proprietaireId);
    }
}
