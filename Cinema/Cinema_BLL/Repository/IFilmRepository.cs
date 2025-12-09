using Cinema_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_BLL.Repository
{
    public interface IFilmRepository
    {
        bool Create(Film film);
        IEnumerable<Film> GetAll();
        Film GetOneById(int id);
        bool Exist(int id);
        bool Delete(int id);
    }
}
