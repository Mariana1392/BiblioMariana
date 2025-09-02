using BiblioMariana.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BiblioMariana.Models
{
    public class Prestamo
    {
        public int PrestamoId { get; set; }


        [Display(Name = "Libro"), Required]
        public int LibroId { get; set; }
        public Libro? Libro { get; set; }


        [Display(Name = "Usuario"), Required]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }


        [Display(Name = "Fecha de Inicio"), DataType(DataType.Date), Required]
        public DateTime FechaInicio { get; set; } = DateTime.Today;


        [Display(Name = "Fecha de Fin"), DataType(DataType.Date)]
        public DateTime? FechaFin { get; set; }


        // Propiedad calculada (no mapeada) para saber si está activo
        [NotMapped]
        public bool Activo => !FechaFin.HasValue;
    }
}