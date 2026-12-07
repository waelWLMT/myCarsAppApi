using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;

namespace Core.Models
{
    public class Intervention
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public TypeIntervention TypeIntervention { get; set; }
        public string Commentaire { get; set; }        
        public string Date { get; set; }

        [ForeignKey(nameof(Vehicule))]
        public int VehiculeId { get; set; }

        public virtual Vehicule Vehicule { get; set; }
    }
}
