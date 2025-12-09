using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_Domain.Entities
{
    public class Film
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public DateTime DateSortie { get; set; } = DateTime.MinValue;

        public Film(int id, string titre, DateTime dateSortie)
        {
            Id = id;
            Titre = titre;
            DateSortie = dateSortie;
        }

        public Film()
        {
        }
    }
}
