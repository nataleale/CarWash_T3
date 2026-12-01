using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaIdentidad;

namespace CapaLogica
{
    public class logDiagnostico
    {
        #region singleton
        // Patron Singleton
        private static readonly logDiagnostico _instancia = new logDiagnostico();
        public static logDiagnostico Instancia
        {
            get { return logDiagnostico._instancia; }
        }
        #endregion singleton

        #region metodos
        public DataTable Listar()
        {
            return datDiagnostico.Instancia.Listar();
        }

        public int Registrar(entDiagnostico o)
        {
            if (o.idVehiculo <= 0) throw new ApplicationException("Seleccione el cliente y su vehículo.");
            if (o.idEmpleado <= 0) throw new ApplicationException("Seleccione el mecánico.");
            if (string.IsNullOrWhiteSpace(o.fallas)) throw new ApplicationException("Describa las fallas identificadas.");
            if (o.costo < 0) throw new ApplicationException("El costo del diagnóstico no puede ser negativo.");
            return datDiagnostico.Instancia.Registrar(o);
        }
        #endregion metodos
    }
}
