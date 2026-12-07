using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace BLL.IServices
{
    public interface IInterventionService
    {
        Intervention AddIntervention(Intervention intervention);
        Intervention UpdateIntervention(Intervention intervention, int id);
        List<Intervention> GetAllIntervention();
        Intervention GetInterventionById(int id);
        Intervention GetInterventionByIdVehicule(int vehiculeId);
        void DeleteIntervention(int id);

    }
}
