using Cinema_DAL.Repositories;
using Cinema_Domain.Entities;
using System.Data.Common;
using Cinema_DAL.Mappers;
using System.Data;
using Cinema_DAL.Extension;

namespace Cinema_DAL.Services
{
    public class FilmService : IFilmRepository
    {
        private readonly DbConnection _connection;

        public FilmService(DbConnection connection)
        {
            _connection = connection;
        }

        public bool Create(Film film)
        {
            _connection.Open();
            using (DbCommand command = _connection.CreateCommand()) {
                command.CommandText = "INSERT INTO [Film] (Titre,DateSortie) VALUES (@titre,@date)";
                Console.WriteLine(film);
                command.AddParameter("@titre", DbType.String, film.Titre);
                command.AddParameter("@date",DbType.DateTime, film.DateSortie);
                try
                {

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }catch(Exception ex) {
                    throw new Exception(ex.Message);
                }
            }
        }

        public bool Delete(int id)
        {
            _connection.Open();
            using (DbCommand command = _connection.CreateCommand()) {
                command.CommandText = "DELETE FROM [Film] WHERE Id = @id";
                command.AddParameter("@id",DbType.Int32 , id);
                try
                {
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }catch(Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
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
