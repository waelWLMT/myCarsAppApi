using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace BLL.IServices
{
    public interface IVehiculeService
    {
        Vehicule GetVehiculeById(int id);
        List<Vehicule> GetAllVehicules();
        List<Vehicule> GetAllVehiculesByUserId(int userId);
        Vehicule AddVehicule(Vehicule vehicule);
        void DeleteVehicule(int id);


    }
}
