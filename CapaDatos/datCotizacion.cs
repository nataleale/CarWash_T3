using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using CapaIdentidad;

namespace CapaDatos
{
    public class datCotizacion
    {
        #region singleton

        private static readonly datCotizacion _instancia = new datCotizacion();
        public static datCotizacion Instancia
        {
            get { return datCotizacion._instancia; }
        }
        #endregion singleton

        #region metodos

        public DataTable Listar(string estado)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarCotizacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@estado", (object)estado ?? DBNull.Value);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    dt.Load(dr);
                }
            }
            return dt;
        }

  
        public DataTable Detalle(int idCotizacion)
        {
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spDetalleCotizacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    dt.Load(dr);
                }
            }
            return dt;
        }


        public int Registrar(entCotizacion o)
        {
            string json = new JavaScriptSerializer().Serialize(o.detalle);
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spRegistrarCotizacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idDiagnostico", o.idDiagnostico);
                cmd.Parameters.AddWithValue("@detalle", json);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        public void Responder(int idCotizacion, bool aceptada)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spResponderCotizacion", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                cmd.Parameters.AddWithValue("@aceptada", aceptada);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable ListarServicios()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarServicio", cn))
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
        #endregion metodos
    }
}
