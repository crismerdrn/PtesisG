using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMInsumoProducto
    {
        public int id_insumo_producto { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un Producto")]
        [Display(Name = "Producto")]
        public int PRODUCTO_id_producto { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un Insumo")]
        [Display(Name = "Insumo")]
        public int INSUMO_id_insumo { get; set; }

        [Required(ErrorMessage = "La cantidad requerida es obligatoria")]
        [Range(0.0001, 999999.9999, ErrorMessage = "La cantidad debe ser mayor a cero (mínimo 0.0001)")]
        [Display(Name = "Cantidad Requerida")]
        [RegularExpression(@"^\d+(\.\d{1,4})?$", ErrorMessage = "Formato inválido. Use punto decimal (ej: 3.5000)")]
        public decimal cantidad_requerida { get; set; }

        [StringLength(500)]
        [Display(Name = "Observaciones")]
        public string observaciones { get; set; }

        // FIJO: siempre se descuenta. GUARNICION: solo si se marca al vender. PRESA: se elige una al vender.
        public string tipo_consumo { get; set; } = "FIJO";

        public bool estado { get; set; } = true;
        public DateTime fecha_registro { get; set; } = DateTime.Now;
        public DateTime? fecha_actualizacion { get; set; }

        // Propiedades para mostrar en vistas
        public string NombreProducto { get; set; }
        public string NombreInsumo { get; set; }
        public string DescripcionInsumo { get; set; }
        public string MedidaInsumo { get; set; }
        public string AbreviaturaMedida { get; set; }
        public decimal PrecioVentaProducto { get; set; }

        public string DescripcionProducto { get; set; }
        public decimal? UltimoPrecioCompra { get; set; }
        public decimal? StockActual { get; set; }
        public decimal? StockMinimo { get; set; }

        /// <summary>
        /// Consumo por unidad vendida tal como lo descuenta sp_Venta_RegistrarConStock:
        /// la cantidad de la receta está en la unidad del insumo y se descuenta tal cual.
        /// </summary>
        public string ConsumoPorUnidad
        {
            get { return FormatearConsumo(cantidad_requerida, AbreviaturaMedida, MedidaInsumo); }
        }

        public static string FormatearConsumo(decimal cantidad, string abreviatura, string medida)
        {
            string abrev = (abreviatura ?? "").Trim();
            return $"{cantidad:#,##0.####} {(string.IsNullOrEmpty(abrev) ? medida : abrev)}";
        }

        /// <summary>
        /// Precio por unidad chica (gr, ml): con 2 decimales Bs 0.0022 se vería como 0.00 y Bs 0.015 como 0.02.
        /// </summary>
        public static string FormatearPrecio(decimal precio)
        {
            return precio != 0 && Math.Abs(precio) < 1m ? precio.ToString("0.00####") : precio.ToString("N2");
        }

        // Constructor para inicializar propiedades
        public CMInsumoProducto()
        {
            observaciones = string.Empty;
            NombreProducto = string.Empty;
            NombreInsumo = string.Empty;
            DescripcionInsumo = string.Empty;
            MedidaInsumo = string.Empty;
            AbreviaturaMedida = string.Empty;
            DescripcionProducto = string.Empty;
        }
    }


    public class CMCostoProduccion
    {
        public int id_producto { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal CostoTotalProduccion { get; set; }
        public decimal GananciaUnitaria { get; set; }
        public decimal PorcentajeMargen { get; set; }
        public int TotalInsumos { get; set; }
        public int? UnidadesMaximasProducibles { get; set; }
        public string ClasificacionRentabilidad { get; set; }
        public DateTime FechaCalculo { get; set; } = DateTime.Now;
    }

    public class CMDetalleCostoProduccion
    {
        public int id_insumo_producto { get; set; }
        public string NombreInsumo { get; set; }
        public decimal cantidad_requerida { get; set; }
        public string MedidaInsumo { get; set; }
        public string AbreviaturaMedida { get; set; }
        public decimal UltimoPrecioCompra { get; set; }
        public decimal PrecioPromedio3Meses { get; set; }
        public decimal CostoInsumo { get; set; }
        public decimal? StockActual { get; set; }
        public int? UnidadesProducibles { get; set; }
        public decimal PorcentajeCosto { get; set; }
        public string tipo_consumo { get; set; } = "FIJO";
    }

    public class CMValidacionStocks
    {
        public int IdInsumo { get; set; }
        public string NombreInsumo { get; set; }
        public decimal CantidadRequerida { get; set; }
        public decimal StockActual { get; set; }
        public decimal CantidadNecesaria { get; set; }
        public bool Suficiente { get; set; }
        public int UnidadesPosibles { get; set; }
    }

    public class CMResumenValidacionStock
    {
        public bool StockSuficiente { get; set; }
        public string MensajeValidacion { get; set; }
        public int UnidadesMaximasProducibles { get; set; }
        public int CantidadSolicitada { get; set; }
        public string Recomendacion { get; set; }
    }

    public class CMRentabilidadProducto
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal CostoProduccion { get; set; }
        public decimal GananciaUnitaria { get; set; }
        public decimal PorcentajeMargen { get; set; }
        public int TotalInsumos { get; set; }
        public bool EstadoProducto { get; set; }
        public decimal StockActual { get; set; }
        public int VentasUltimoMes { get; set; }
        public string Clasificacion { get; set; }
        public decimal GananciaTotalMes { get; set; }
        public decimal ValorInventario { get; set; }
        public decimal DiasRotacion { get; set; }
    }
}
