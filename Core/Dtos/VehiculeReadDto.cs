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
    public class VehiculeReadDto
    {
        public int Id { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public int Immatriculation { get; set; }
        public TypeVehicule TypeVehicule { get; set; }
        public int ProprietaireId { get; set; }
        public UserReadDto Proprietaire { get; set; }
        public ICollection<InterventionReadDto> Historique { get; set; }
    }
}
