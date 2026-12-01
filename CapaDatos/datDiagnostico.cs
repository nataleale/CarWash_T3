using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaIdentidad;

namespace CapaDatos
{
    public class datDiagnostico
    {
        #region singleton
        // Patrón Singleton
        private static readonly datDiagnostico _instancia = new datDiagnostico();
        public static datDiagnostico Instancia
        {
            get { return datDiagnostico._instancia; }
        }
        #endregion singleton

        #region metodos

        // Listado
        public DataTable Listar()
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarDiagnostico", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    dt.Load(dr);
                }
            }
            return dt;
        }

        public int Registrar(entDiagnostico o)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spRegistrarDiagnostico", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idVehiculo", o.idVehiculo);
                cmd.Parameters.AddWithValue("@idEmpleado", o.idEmpleado);
                cmd.Parameters.AddWithValue("@fallas", (object)o.fallas ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@observaciones", (object)o.observaciones ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@costo", o.costo);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        #endregion metodos
    }
}
