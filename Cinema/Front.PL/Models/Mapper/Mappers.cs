using Dom = Cinema_Domain.Entities;
using Front.PL.ViewModels;

namespace Front.PL.Models.Mapper
{
    public static  class Mappers
    {
        public static DisplayFilm ToDisplay(this Dom.Film film)
        {
            return new DisplayFilm(            
                id : film.Id,
                titre : film.Titre,
                dateSortie : film.DateSortie
            );
        }

    }
}
