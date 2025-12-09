using System.ComponentModel.DataAnnotations;

namespace Front.PL.Models.Film
{
    public class CreateFilm
    {
        
        public int Id { get; set; }

        [Required(ErrorMessage ="Le titre du film est requis.")]
        [StringLength(150,ErrorMessage ="Le titre du film ne peux pas dépasser 150 caracteres")]
        public string Titre { get; set; }

        [Required(ErrorMessage ="La date du film est requis")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode =true,DataFormatString ="dd-MM-yyyy")]
        public DateTime DateSortie { get; set; }    
    }
}
