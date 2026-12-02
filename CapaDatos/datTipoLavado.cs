using CapaIdentidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class datTipoLavado
    {
        // Patron Singleton
        private static readonly datTipoLavado _instancia = new datTipoLavado();

        public static datTipoLavado Instancia
        {
            get { return datTipoLavado._instancia; }
        }

        ////////////////////// Listado
        public List<entTipoLavado> ListarTipoLavado()
        {
            List<entTipoLavado> lista = new List<entTipoLavado>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarTipoLavado", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entTipoLavado o = new entTipoLavado();

                        o.idTipoLavado = Convert.ToInt32(dr["idTipoLavado"]);
                        o.nombreLavado = dr["nombreLavado"].ToString();
                        o.precioLavado = Convert.ToDecimal(dr["precioLavado"]);

                        lista.Add(o);
                    }
                }
            }

            return lista;
        }

    }
}
