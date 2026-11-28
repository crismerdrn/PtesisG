using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMDetalleCompra
    {
        public int id_detalleCompra { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal cantidad { get; set; }
        public decimal subtotal { get; set; }
        public int COMPRA_id_compra { get; set; }
        public int? PRODUCTO_id_producto { get; set; }
        public int? INSUMO_id_insumo { get; set; }

        public string TipoItem { get; set; } 
        public int IdItemSeleccionado { get; set; } 
        public string NombreItem { get; set; }
        public string DescripcionItem { get; set; }
        public string MedidaItem { get; set; }
        public string AbreviaturaMedida { get; set; }
        public decimal StockActual { get; set; }

        // Presentación de compra (ej. Quintal). cantidad y precioUnitario quedan en la unidad del insumo.
        public int? IdPresentacion { get; set; }
        public string NombrePresentacion { get; set; }
        public decimal? cantidad_presentacion { get; set; }

        // Cantidad pedida al proveedor; cantidad es lo recibido. NULL en compras sin recepción.
        public decimal? cantidad_pedida { get; set; }

        public bool TieneFaltante => cantidad_pedida.HasValue && cantidad < cantidad_pedida.Value;

        /// <summary>
        /// Agrupa las líneas que agregó una presentación con varios insumos (pollo entero -> presas)
        /// bajo la línea que se compró. Devuelve cada línea principal con sus componentes.
        /// </summary>
        public static List<KeyValuePair<CMDetalleCompra, List<CMDetalleCompra>>> AgruparPorPresentacion(IEnumerable<CMDetalleCompra> detalles)
        {
            var lineas = new List<KeyValuePair<CMDetalleCompra, List<CMDetalleCompra>>>();
            var principalPorPresentacion = new Dictionary<int, KeyValuePair<CMDetalleCompra, List<CMDetalleCompra>>>();
            foreach (var d in detalles ?? Enumerable.Empty<CMDetalleCompra>())
            {
                KeyValuePair<CMDetalleCompra, List<CMDetalleCompra>> principal;
                if (d.IdPresentacion.HasValue
                    && principalPorPresentacion.TryGetValue(d.IdPresentacion.Value, out principal)
                    && principal.Key.INSUMO_id_insumo != d.INSUMO_id_insumo)
                {
                    principal.Value.Add(d);
                    continue;
                }
                var linea = new KeyValuePair<CMDetalleCompra, List<CMDetalleCompra>>(d, new List<CMDetalleCompra>());
                lineas.Add(linea);
                if (d.IdPresentacion.HasValue)
                {
                    principalPorPresentacion[d.IdPresentacion.Value] = linea;
                }
            }
            return lineas;
        }
    }
}
