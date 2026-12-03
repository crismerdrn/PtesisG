using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMPolleria
    {
        public int id_polleria { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 250 caracteres.")]
        [RegularExpression(Patrones.Texto, ErrorMessage = Patrones.MsjTexto)]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "La dirección es obligatoria.")]
        [StringLength(250, MinimumLength = 3, ErrorMessage = "Debe tener entre 3 y 250 caracteres.")]
        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(Patrones.Telefono, ErrorMessage = Patrones.MsjTelefono)]
        public string Telefono { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }

        public int CantidadProductos { get; set; }
        public int CantidadInsumos { get; set; }

    }
}
