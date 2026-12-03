using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMStockTransferVenta
    {
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un producto.")]
        public int id_producto { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar la pollería de origen.")]
        public int id_polleria_origen { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar la pollería de destino.")]
        public int id_polleria_destino { get; set; }
        [Range(0.0001, 99999999, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public decimal cantidad { get; set; }
        public int id_usuario { get; set; }
        [StringLength(500, ErrorMessage = "No puede superar los 500 caracteres.")]
        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]
        public string observaciones { get; set; }

        // Propiedades para mostrar
        public string producto_nombre { get; set; }
        public string polleria_origen_nombre { get; set; }
        public string polleria_destino_nombre { get; set; }
        public decimal stock_disponible_origen { get; set; }
    }
}
