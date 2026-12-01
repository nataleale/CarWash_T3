using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public  class datServicioLavado
    {
        public int idRegSerLavado { get; set; }

        public DateTime fechaLavado { get; set; }

        public int idVehiculo { get; set; }

        public int idEmpleado { get; set; }

        public int idTipoLavado { get; set; }

        public string obserLavado { get; set; }

        public decimal precioLavado { get; set; }

        public string placa { get; set; }

    }
}
