using System.Data;
using Cinema_Domain.Entities;

namespace Cinema_DAL.Mappers
{
    public static class FilmMapper
    {
        public static Film ToFilm(this IDataRecord record)
        {
            return new Film()
            {
                Id = (int)record["Id"],
                Titre = (string)record["Titre"],
                DateSortie = (DateTime)record["DateSortie"]
            };
        }
    }
}
