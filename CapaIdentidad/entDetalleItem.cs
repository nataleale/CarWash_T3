using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaIdentidad
{
    // Detalle cotizacion
    public class entDetalleItem
    {
        public int? idMaterial { get; set; }
        public int? idServicio { get; set; }
        public string descripcion { get; set; }
        public int cantidad { get; set; }
        public decimal precioUnitario { get; set; }
    }
}