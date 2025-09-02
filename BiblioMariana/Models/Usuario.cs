using BiblioMariana.Models;
using System.ComponentModel.DataAnnotations;


namespace BiblioMariana.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }


        [Required, StringLength(150)]
        public string Nombre { get; set; } = string.Empty;


        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(250, ErrorMessage = "La dirección no puede superar los 250 caracteres")]
        public string Direccion { get; set; } = string.Empty;


        [Required(ErrorMessage = "El número de teléfono es obligatorio")]
        [RegularExpression(@"^[0-9]{7,10}$", ErrorMessage = "El número debe tener entre 7 y 10 dígitos")]
        public string NumeroTelefono { get; set; } = string.Empty;

        // Navegación
        public ICollection<Prestamo> Prestamos { get; set; } = new List<Prestamo>();
    }
}