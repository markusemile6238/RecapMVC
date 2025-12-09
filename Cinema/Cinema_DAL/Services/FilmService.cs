using Cinema_DAL.Repositories;
using Cinema_Domain.Entities;
using System.Data.Common;
using Cinema_DAL.Mappers;

namespace Cinema_DAL.Services
{
    public class FilmService : IFilmRepository
    {
        private readonly DbConnection _connection;

        public FilmService(DbConnection connection)
        {
            _connection = connection;
        }

        public int Create(Film film)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Film> GetAll()
        {
            List<Film> filmList = new List<Film>();
            _connection.Open();
            using (DbCommand command = _connection.CreateCommand()) {
                command.CommandText = "SELECT * FROM Film";
                using (DbDataReader reader = command.ExecuteReader()) {
                        Console.WriteLine("Service.DAL");
                    while (reader.Read()) {
                        Console.WriteLine("la");
                        filmList.Add(reader.ToFilm());
                    }
                   
                }
            }
            _connection.Close();            
            return filmList;
        }

        public Film? GetById(int id)
        {
            throw new NotImplementedException();
        }

        public bool Update(int id)
        {
            throw new NotImplementedException();
        }
    }
}
