using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMClientes
    {
        
        public int id_cliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]

        [StringLength(250, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 250 caracteres.")]

        [RegularExpression(Patrones.Letras, ErrorMessage = Patrones.MsjLetras)]

        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]

        [StringLength(250, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 250 caracteres.")]

        [RegularExpression(Patrones.Letras, ErrorMessage = Patrones.MsjLetras)]

        public string Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]

        [RegularExpression(Patrones.Telefono, ErrorMessage = Patrones.MsjTelefono)]

        public string Telefono { get; set; }

        [StringLength(250, ErrorMessage = "No puede superar los 250 caracteres.")]

        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]

        public string Direccion { get; set; }

        [StringLength(250, ErrorMessage = "No puede superar los 250 caracteres.")]

        [EmailAddress(ErrorMessage = "Formato de correo inválido. Ej: nombre@correo.com")]

        public string Email { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string NombreCompleto
        {
            get { return $"{Nombre} {Apellido}"; }
        }
    }
}
