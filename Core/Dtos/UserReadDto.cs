using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Models;

namespace Core.Dtos
{
    public class UserReadDto
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Login { get; set; }        
        public string AdresseMail { get; set; }
        public virtual ICollection<VehiculeReadDto> Vehicules { get; set; }
    }
}
