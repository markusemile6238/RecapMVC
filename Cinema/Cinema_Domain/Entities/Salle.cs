using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Domain.Entities
{
    public class Salle
    {        
            public int Id { get; set; }
            public string Nom { get; set; }

            public Salle(int id, string nom)
            {
                Id = id;
                Nom =nom;
            }
        
    }
}
