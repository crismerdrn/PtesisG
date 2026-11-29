using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMStock
    {
       
            public int id_stock { get; set; }
            public decimal stock_actual { get; set; }
            public decimal stock_minimo { get; set; }
            public DateTime Fecha_ultimo_movimiento { get; set; }
            public int PRODUCTO_id_producto { get; set; }
            public int POLLERIA_id_polleria { get; set; }

            // Propiedades para mostrar
            public string producto_nombre { get; set; }
            public string producto_descripcion { get; set; }
            public decimal precio_venta { get; set; }
            public string tipo_producto { get; set; }
            public string medida { get; set; }
            public string abreviatura { get; set; }
            public string polleria_nombre { get; set; }
            public string estado_stock { get; set; }
            // Cantidad en compras PENDIENTES: pedida pero aún no recibida físicamente.
            public decimal por_recibir { get; set; }

            // Objetos relacionados
            public CMProducto oProducto { get; set; }
            public CMPolleria oPolleria { get; set; }

            public CMStock()
            {
                oProducto = new CMProducto();
                oPolleria = new CMPolleria();
            }
        }

        public class CMStockInsumo
        {
            public int id_stock_insumo { get; set; }
            public decimal stock_actual { get; set; }
            public decimal stock_minimo { get; set; }
            public DateTime Fecha_ultimo_movimiento { get; set; }
            public int INSUMO_id_insumo { get; set; }
            public int POLLERIA_id_polleria { get; set; }

            // Propiedades para mostrar
            public string insumo_nombre { get; set; }
            public string insumo_descripcion { get; set; }
            public string medida { get; set; }
            public string abreviatura { get; set; }
            public string polleria_nombre { get; set; }
            public string estado_stock { get; set; }
            // Cantidad en compras PENDIENTES: pedida pero aún no recibida físicamente.
            public decimal por_recibir { get; set; }

            // Objetos relacionados
            public CMInsumo oInsumo { get; set; }
            public CMPolleria oPolleria { get; set; }

            public CMStockInsumo()
            {
                oInsumo = new CMInsumo();
                oPolleria = new CMPolleria();
            }
        }

        public class CMMovimientosStock
        {
            public int id_movimiento { get; set; }
            public DateTime fecha_movimiento { get; set; }
            public string tipo_movimiento { get; set; }
            public int id_referencia { get; set; }
            public string tipo_referencia { get; set; }
            public int id_item { get; set; }
            public string tipo_item { get; set; }
            public decimal cantidad { get; set; }
            public decimal stock_anterior { get; set; }
            public decimal stock_nuevo { get; set; }
            public int id_polleria { get; set; }
            public int id_usuario { get; set; }
            public string observaciones { get; set; }
            public DateTime fecha_registro { get; set; }

            // Propiedades para mostrar
            public string item_nombre { get; set; }
            public string polleria_nombre { get; set; }
            public string usuario_nombre { get; set; }

            // Propiedades calculadas
            public string entrada_salida
            {
                get
                {
                    return cantidad > 0 ? "ENTRADA" : "SALIDA";
                }
            }
            public decimal cantidad_absoluta
            {
                get
                {
                    return Math.Abs(cantidad);
                }
            }
        }

    //Stock Ajuste

    // CMStockTransferVenta

}


namespace CapaModelo
{
    public class CMPlatoLinea
    {
        public int IdInsumo { get; set; }
        public string NombreInsumo { get; set; }
        public string Abreviatura { get; set; }
        public string TipoConsumo { get; set; }
        public decimal CantidadRequerida { get; set; }
        public decimal StockActual { get; set; }

        public int Platos
        {
            get { return CantidadRequerida > 0 && StockActual > 0 ? (int)System.Math.Floor(StockActual / CantidadRequerida) : 0; }
        }
    }

    /// <summary>
    /// Platos que alcanzan con el stock disponible: las guarniciones son opcionales y
    /// de la presa a elegir cuenta la que más rinde (misma regla que Rentabilidad).
    /// </summary>
    public class CMPlatoDisponible
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public System.Collections.Generic.List<CMPlatoLinea> Lineas { get; set; } = new System.Collections.Generic.List<CMPlatoLinea>();

        public System.Collections.Generic.IEnumerable<CMPlatoLinea> Fijos => System.Linq.Enumerable.Where(Lineas, l => l.TipoConsumo == "FIJO");
        public System.Collections.Generic.IEnumerable<CMPlatoLinea> Presas => System.Linq.Enumerable.Where(Lineas, l => l.TipoConsumo == "PRESA");
        public System.Collections.Generic.IEnumerable<CMPlatoLinea> Guarniciones => System.Linq.Enumerable.Where(Lineas, l => l.TipoConsumo == "GUARNICION");

        public int Platos
        {
            get
            {
                var limites = System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(Fijos, l => l.Platos));
                if (System.Linq.Enumerable.Any(Presas))
                    limites.Add(System.Linq.Enumerable.Max(Presas, l => l.Platos));
                if (limites.Count == 0)
                    limites = System.Linq.Enumerable.ToList(System.Linq.Enumerable.Select(Lineas, l => l.Platos));
                return limites.Count == 0 ? 0 : System.Linq.Enumerable.Min(limites);
            }
        }

        /// <summary>Platos con esa presa o guarnición, limitados también por los insumos fijos.</summary>
        public int PlatosCon(CMPlatoLinea linea)
        {
            int platos = linea.Platos;
            foreach (var l in Fijos)
                platos = System.Math.Min(platos, l.Platos);
            if (linea.TipoConsumo == "GUARNICION" && System.Linq.Enumerable.Any(Presas))
                platos = System.Math.Min(platos, System.Linq.Enumerable.Max(Presas, l => l.Platos));
            return platos;
        }

        public string Limitante
        {
            get
            {
                int platos = Platos;
                foreach (var l in Fijos)
                    if (l.Platos == platos) return $"{l.NombreInsumo} ({l.StockActual:#,##0.####} {l.Abreviatura})";
                if (System.Linq.Enumerable.Any(Presas)) return "Presas disponibles";
                foreach (var l in Lineas)
                    if (l.Platos == platos) return $"{l.NombreInsumo} ({l.StockActual:#,##0.####} {l.Abreviatura})";
                return "";
            }
        }
    }

    public class CMPlatosDisponiblesVista
    {
        public string NombrePolleria { get; set; }
        public System.Collections.Generic.List<CMPlatoLinea> StockPresas { get; set; } = new System.Collections.Generic.List<CMPlatoLinea>();
        public System.Collections.Generic.List<CMPlatoDisponible> Productos { get; set; } = new System.Collections.Generic.List<CMPlatoDisponible>();
    }
}
