using Cinema_BLL.Repository;
using Dal = Cinema_DAL.Repositories;
using Cinema_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema_BLL.Services
{
    public class FilmService : IFilmRepository
    {
        private readonly Dal.IFilmRepository _filmRepository;

        public FilmService(Dal.IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
        }

        public bool Create(Film film)
        {
            try
            {
                _filmRepository.Create(film);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            return _filmRepository.Delete(id);
        }

        public bool Exist(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Film> GetAll()
        {
           return _filmRepository.GetAll();
        }

        public Film GetOneById(int id)
        {
            throw new NotImplementedException();
        }
    }
}
