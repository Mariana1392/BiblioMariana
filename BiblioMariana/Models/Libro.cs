using BiblioMariana.Models;
using System.ComponentModel.DataAnnotations;

namespace BiblioMariana.Models
{
    public class Libro
    {
        public int LibroId { get; set; }


        [Required, StringLength(200)]
        public string Titulo { get; set; } = string.Empty;


        [Required, StringLength(150)]
        public string Autor { get; set; } = string.Empty;


        [Required, StringLength(100)]
        public string Genero { get; set; } = string.Empty;


        [Display(Name = "Año de Publicación"), Range(1500, 2100)]
        public int AnioPublicacion { get; set; }


        // Navegación
        public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
    }
}