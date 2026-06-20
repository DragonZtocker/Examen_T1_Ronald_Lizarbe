using System.ComponentModel.DataAnnotations;

namespace T1_Lizarbe_Ronald.Models
{
    // 3.2 Capa Modelo: clase Distribuidor.
    // Todos los atributos son obligatorios y AnioInicioOperacion debe estar entre 1900 y 3000.
    public class Distribuidor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del distribuidor es obligatorio.")]
        [Display(Name = "Nombre del Distribuidor")]
        [StringLength(100)]
        public string NombreDistribuidor { get; set; } = string.Empty;

        [Required(ErrorMessage = "La razón social es obligatoria.")]
        [Display(Name = "Razón Social")]
        [StringLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [Display(Name = "Teléfono")]
        [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año de inicio de operación es obligatorio.")]
        [Display(Name = "Año Inicio Operación")]
        [Range(1900, 3000, ErrorMessage = "El año de inicio de operación debe estar entre 1900 y 3000.")]
        public int AnioInicioOperacion { get; set; }

        [Required(ErrorMessage = "El contacto es obligatorio.")]
        [Display(Name = "Contacto")]
        [StringLength(100)]
        public string Contacto { get; set; } = string.Empty;
    }
}
