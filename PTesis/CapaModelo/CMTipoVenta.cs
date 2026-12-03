using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CapaModelo
{
    public class CMTipoVenta
    {
        public int id_tipoVenta { get; set; }

        [Required(ErrorMessage = "El nombre del tipo de venta es obligatorio")]
        [Display(Name = "Nombre")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 50 caracteres.")]
        [RegularExpression(Patrones.Texto, ErrorMessage = Patrones.MsjTexto)]
        public string nombre { get; set; }

        [StringLength(150, ErrorMessage = "La descripción no puede superar los 150 caracteres")]
        [Display(Name = "Descripción")]
        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]
        public string descripcion { get; set; }

        [Display(Name = "Estado")]
        public bool estado { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime fecha_registro { get; set; }

        public CMTipoVenta()
        {
            estado = true;
            fecha_registro = DateTime.Now;
        }
    }
}
