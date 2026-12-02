using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaIdentidad
{
    public class entServicioLavado
    {
        public int idRegSerLavado { get; set; }

        public DateTime fechaLavado { get; set; }

        public int idVehiculo { get; set; }

        public int idEmpleado { get; set; }

        public int idTipoLavado { get; set; }

        public string obserLavado { get; set; }

        public decimal precioLavado { get; set; }

        public string placa { get; set; }

        public string razonSocial { get; set; }
        public string nombreEmpleado { get; set; }
        public string nombreLavado { get; set; }

    }
}
