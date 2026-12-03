using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaIdentidad;
using System.Data.SqlClient;
using System.Data;
namespace CapaDatos
{
    public  class datServicioLavado
    {
        // Patron Singleton
        private static readonly datServicioLavado _instancia = new datServicioLavado();

        public static datServicioLavado Instancia
        {
            get { return datServicioLavado._instancia; }
        }


        ////////////////////// Listado
        public List<entServicioLavado> ListarServicioLavado()
        {
            List<entServicioLavado> lista = new List<entServicioLavado>();

            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarServicioLavado", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entServicioLavado o = new entServicioLavado();

                        o.idRegSerLavado = Convert.ToInt32(dr["idRegSerLavado"]);
                        o.fechaLavado = Convert.ToDateTime(dr["fechaLavado"]);
                        o.idVehiculo = Convert.ToInt32(dr["idVehiculo"]);
                        o.idEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                        o.idTipoLavado = Convert.ToInt32(dr["idTipoLavado"]);

                        o.razonSocial = dr["razonSocial"].ToString();
                        o.placa = dr["placa"].ToString();
                        o.nombreEmpleado = dr["nombreEmpleado"].ToString();
                        o.nombreLavado = dr["nombreLavado"].ToString();

                        o.obserLavado = dr["obserLavado"].ToString();
                        o.precioLavado = Convert.ToDecimal(dr["precioLavado"]);

                        lista.Add(o);
                    }
                }
            }

            return lista;
        }

        ////////////////////// Insertar
        public Boolean InsertarServicioLavado(entServicioLavado o)
        {
            try
            {
                using (SqlConnection cn = Conexion.Instancia.Conectar())
                using (SqlCommand cmd = new SqlCommand("spInsertarServicioLavado", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@fechaLavado", o.fechaLavado);
                    cmd.Parameters.AddWithValue("@idVehiculo", o.idVehiculo);
                    cmd.Parameters.AddWithValue("@idEmpleado", o.idEmpleado);
                    cmd.Parameters.AddWithValue("@idTipoLavado", o.idTipoLavado);
                    cmd.Parameters.AddWithValue("@obserLavado",
                        (object)o.obserLavado ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@precioLavado", o.precioLavado);

                    cn.Open();

                    cmd.ExecuteNonQuery();

                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en datServicioLavado: " + ex.Message);
            }

        }

    }
}
