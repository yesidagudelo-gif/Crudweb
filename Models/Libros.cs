using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebSegundocorte.Models
{
    public class Libros
    {
        // Identificador del libro
        [System.ComponentModel.DataAnnotations.Key]
        public int LibroId { get; set; }

        // Relación con Libreria (id de la libreria)
        public int LibreriaId { get; set; }
        public Libreria? Libreria { get; set; }

        [Required(ErrorMessage = "El tipo es obligatorio (Fisico o Digital)")]
        [MaxLength(50, ErrorMessage = "El tipo no puede superar los 50 caracteres")]
        public string Tipo { get; set; }

        [MaxLength(100, ErrorMessage = "El genero no puede superar los 100 caracteres")]
        public string? Genero { get; set; }

    }
}