using System;
using System.ComponentModel.DataAnnotations;

namespace ControlClientes.Abstracciones.ModelosDTO
{
    public class ClienteDTO
    {
        [Required(ErrorMessage = "La cédula es obligatoria.")]
        [StringLength(12, MinimumLength = 9, ErrorMessage = "La cédula debe tener entre 9 y 12 dígitos.")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string PrimerApellido { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        public string SegundoApellido { get; set; }

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(18, 100, ErrorMessage = "Edad mínima de 18 años")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El numero telefono es obligatorio.")]
        [RegularExpression(@"^[2678][0-9]{7}$", ErrorMessage = "Ingrese un número de teléfono nacional válido.")]
        public string Telefono { get; set; }

        public DateTime? FechaCreacion { get; set; }
    }
}
