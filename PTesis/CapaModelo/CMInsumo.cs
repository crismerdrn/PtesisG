using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaModelo
{
    public class CMInsumo
    {
        public int id_insumo { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "Debe tener entre 2 y 250 caracteres.")]
        [RegularExpression(Patrones.Texto, ErrorMessage = Patrones.MsjTexto)]
        public string nombre { get; set; }
        [StringLength(500, ErrorMessage = "No puede superar los 500 caracteres.")]
        [RegularExpression(Patrones.SinEtiquetas, ErrorMessage = Patrones.MsjSinEtiquetas)]
        public string descripcion { get; set; }
        public bool estado { get; set; }
        public DateTime fecha_registro { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una medida.")]

        public int MEDIDAS_id_medida { get; set; }
        public string NombreMedida { get; set; }
        public string Abreviatura { get; set; }

        public CMMedida oMedida { get; set; }

        public CMInsumo()
        {
            oMedida = new CMMedida();
        }
    }
}