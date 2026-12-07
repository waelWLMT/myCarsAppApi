using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Data.IRepositories
{
    public interface IInterventionRepository
    {
        List<Intervention> GetAllInterventions();
        Intervention GetById(int Id);
        Intervention InsertIntervention(Intervention Intervention);
        void DeleteIntervention(int Id);
        Intervention UpdateIntervention(Intervention intervention, int id);
    }
}
