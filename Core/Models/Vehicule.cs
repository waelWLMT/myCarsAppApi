using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Enums;

namespace Core.Models
{
    public class Vehicule
    {
        public int Id { get; set; }
        public string Marque { get; set; }
        public string Modele { get; set; }
        public int Annee { get; set; }
        public int Immatriculation { get; set; }
        public TypeVehicule TypeVehicule { get; set; }

        [ForeignKey(nameof(Proprietaire))]
        public int ProprietaireId { get; set; }
        public virtual User Proprietaire { get; set; }
        public virtual ICollection<Intervention> Historique { get; set; }
    }
}
