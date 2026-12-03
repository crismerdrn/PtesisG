using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMTipoPago
    {
        public int id_tipoPago { get; set; }

        // <-- 2. REGLA DE VALIDACIÓN APLICADA
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 100 caracteres.")]
        [RegularExpression(Patrones.Texto, ErrorMessage = Patrones.MsjTexto)]
        public string nombre { get; set; }

        [StringLength(250, ErrorMessage = "No puede superar los 250 caracteres.")]

        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]

        public string descripcion { get; set; }
        public bool Estado { get; set; }
    }
}