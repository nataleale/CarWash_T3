using CapaDatos;
using CapaIdentidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaLogica
{
    public class logTipoLavado
    {
        // Patron Singleton
        private static readonly logTipoLavado _instancia = new logTipoLavado();

        public static logTipoLavado Instancia
        {
            get { return logTipoLavado._instancia; }
        }

        ////////////////////// Listado
        public List<entTipoLavado> ListarTipoLavado()
        {
            return datTipoLavado.Instancia.ListarTipoLavado();
        }
    }
}
