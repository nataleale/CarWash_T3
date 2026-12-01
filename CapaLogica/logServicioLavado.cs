using CapaDatos;
using CapaIdentidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaLogica
{
    public class logServicioLavado
    {
        private static readonly logServicioLavado _instancia = new logServicioLavado();

        public static logServicioLavado Instancia
        {
            get { return logServicioLavado._instancia; }
        }



       

        public List<entServicioLavado> ListarServicioLavado()
        {
            return datServicioLavado.Instancia.ListarServicioLavado();
        }

        public Boolean InsertarServicioLavado(entServicioLavado o)
        {
            return datServicioLavado.Instancia.InsertarServicioLavado(o);
        }

        

    }
}
