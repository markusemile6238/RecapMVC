using Cinema_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_DAL.Repositories
{
    public interface IFilmRepository
    {
        //Create
        bool Create(Film film);
        
        //Update
        bool Update(int id);

        //Read
        IEnumerable<Film> GetAll();
        Film? GetById(int id);

        //Delete
        bool Delete(int id);


    }
}
