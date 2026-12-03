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
    public class logCotizacion
    {
        #region singleton

        private static readonly logCotizacion _instancia = new logCotizacion();
        public static logCotizacion Instancia
        {
            get { return logCotizacion._instancia; }
        }
        #endregion singleton

        #region metodos
        public DataTable Listar(string estado)
        {
            return datCotizacion.Instancia.Listar(estado);
        }

        public DataTable Detalle(int idCotizacion)
        {
            return datCotizacion.Instancia.Detalle(idCotizacion);
        }

        public int Registrar(entCotizacion o)
        {
            if (o.idDiagnostico <= 0) throw new ApplicationException("Seleccione el diagnóstico a cotizar.");
            if (o.detalle == null || o.detalle.Count == 0) throw new ApplicationException("Agregue al menos un trabajo o material a la cotización.");
            return datCotizacion.Instancia.Registrar(o);
        }

        public void Responder(int idCotizacion, bool aceptada)
        {
            datCotizacion.Instancia.Responder(idCotizacion, aceptada);
        }
        public DataTable ListarServicios()
        {
            return datCotizacion.Instancia.ListarServicios();
        }
        #endregion metodos
    }
}