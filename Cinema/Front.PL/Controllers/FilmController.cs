using Cinema_BLL.Repository;
using Cinema_Domain.Entities;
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
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(Film film)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    _filmRepository.Create(film);
                    TempData["Success"] = "Film ajouter avec succès";

                }
                catch(Exception ex)
                {
                    TempData["Error"] = $"Erreur : {ex.Message}";
                }
                    return RedirectToAction("Index");

            }
            else
            {
                throw new Exception("Film not valid format");
            }


            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int Id)
        {
            try
            {
                _filmRepository.Delete(Id);
                TempData["Success"] = "Film supprimé avec succès";
            }
            catch(Exception ex) 
            {
                TempData["Error"] = $"Erreur : {ex.Message}";
            }
                return RedirectToAction("Index");
        }
    }
}
