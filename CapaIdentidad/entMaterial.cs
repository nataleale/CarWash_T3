using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaIdentidad
{
    public class entMaterial
    {
        public int idMaterial { get; set; }
        public string nombre { get; set; }
        public string descripcion { get; set; }
        public string unidadMedida { get; set; }
        public string categoria { get; set; }
        public decimal precioCompra { get; set; }
        public decimal precioVenta { get; set; }
        public decimal stock { get; set; }
        public int stockMinimo { get; set; }
        public int idProveedor { get; set; }
        public bool estMaterial { get; set; }
        public string proveedorNombre { get; set; }
    }
}