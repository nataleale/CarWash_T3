using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaIdentidad
{
    public class entDiagnostico
    {
        public int idVehiculo { get; set; }
        public int idEmpleado { get; set; }
        public string fallas { get; set; }
        public string observaciones { get; set; }
        public decimal costo { get; set; }
    }
}
