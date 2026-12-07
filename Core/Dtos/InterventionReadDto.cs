using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;
using Core.Models;

namespace Core.Dtos
{
    public class InterventionReadDto
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public TypeIntervention TypeIntervention { get; set; }
        public string Commentaire { get; set; }
        public string Date { get; set; }
        public int VehiculeId { get; set; }
        public virtual VehiculeReadDto Vehicule { get; set; }
    }
}
