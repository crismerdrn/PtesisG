using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMStockAjuste
    {
        public int id_item { get; set; }
        public string tipo_item { get; set; } // "PRODUCTO" o "INSUMO"
        public int id_polleria { get; set; }
        [Range(0, 99999999, ErrorMessage = "El nuevo stock no puede ser negativo.")]
        public decimal nuevo_stock { get; set; }
        public int id_usuario { get; set; }
        [Required(ErrorMessage = "Indique el motivo del ajuste.")]
        [StringLength(500, MinimumLength = 3, ErrorMessage = "El motivo debe tener entre 3 y 500 caracteres.")]
        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]
        public string observaciones { get; set; }
        public decimal stock_actual { get; set; }

        // Propiedades para mostrar
        public string item_nombre { get; set; }
        public string polleria_nombre { get; set; }
    }
}
