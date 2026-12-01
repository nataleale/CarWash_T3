using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaIdentidad
{
    public class entCotizacion
    {
        public int idDiagnostico { get; set; }
        public List<entDetalleItem> detalle { get; set; }
    }
}