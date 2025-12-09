using Cinema_BLL.Repository;
using Front.PL.Models.Mapper;
using Front.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Front.PL.Controllers
{
    public class FilmController : Controller
    {
        private readonly IFilmRepository _filmRepository;

        public FilmController(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository;
        }

        public IActionResult Index()
        {
            Console.WriteLine("in controller");
            IEnumerable<DisplayFilm> films = _filmRepository.GetAll().Select(film=>film.ToDisplay());
            return View(films);


        }
    }
}
