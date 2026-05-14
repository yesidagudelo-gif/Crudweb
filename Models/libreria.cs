using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebSegundocorte.Models
{
    public class Libreria
    {
        public int Id { get; set; }

        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]
        public string Nombre { get; set; }

        [MaxLength(250, ErrorMessage = "La direccion no puede superar los 250 caracteres")]
        public string Direccion { get; set; }

        [MaxLength(100, ErrorMessage = "La ciudad no puede superar los 100 caracteres")]
        public string Ciudad { get; set; }
    }
}