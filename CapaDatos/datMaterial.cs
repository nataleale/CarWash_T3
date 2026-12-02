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
    public class datMaterial
    {

        #region sigleton

        private static readonly datMaterial _instancia = new datMaterial();

        public static datMaterial Instancia
        {
            get
            {
                return datMaterial._instancia;
            }
        }
        #endregion singleton

        #region metodos
        
        public List<entMaterial> ListarMaterial()
        {
            List<entMaterial> lista = new List<entMaterial>();
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spListarMaterial", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        entMaterial o = new entMaterial();
                        o.idMaterial = Convert.ToInt32(dr["idMaterial"]);
                        o.nombre = dr["nombre"].ToString();
                        o.descripcion = dr["descripcion"].ToString();
                        o.unidadMedida = dr["unidadMedida"].ToString();
                        o.categoria = dr["categoria"].ToString();
                        o.precioCompra = Convert.ToDecimal(dr["precioCompra"]);
                        o.precioVenta = Convert.ToDecimal(dr["precioVenta"]);
                        o.stock = Convert.ToDecimal(dr["stock"]);
                        o.stockMinimo = Convert.ToInt32(dr["stockMinimo"]);
                        o.idProveedor = Convert.ToInt32(dr["idProveedor"]);
                        o.estMaterial = Convert.ToBoolean(dr["estMaterial"]);
                        o.proveedorNombre = dr["proveedorNombre"].ToString();
                        lista.Add(o);
                    }
                }
            }
            return lista;
        }

        
        public Boolean InsertarMaterial(entMaterial o)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spInsertarMaterial", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nombre", (object)o.nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@descripcion", (object)o.descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@unidadMedida", (object)o.unidadMedida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@categoria", (object)o.categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@precioCompra", o.precioCompra);
                cmd.Parameters.AddWithValue("@precioVenta", o.precioVenta);
                cmd.Parameters.AddWithValue("@stock", o.stock);
                cmd.Parameters.AddWithValue("@stockMinimo", o.stockMinimo);
                cmd.Parameters.AddWithValue("@idProveedor", o.idProveedor);
                cmd.Parameters.AddWithValue("@estMaterial", o.estMaterial);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        
        public Boolean EditarMaterial(entMaterial o)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spEditarMaterial", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idMaterial", o.idMaterial);
                cmd.Parameters.AddWithValue("@nombre", (object)o.nombre ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@descripcion", (object)o.descripcion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@unidadMedida", (object)o.unidadMedida ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@categoria", (object)o.categoria ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@precioCompra", o.precioCompra);
                cmd.Parameters.AddWithValue("@precioVenta", o.precioVenta);
                cmd.Parameters.AddWithValue("@stock", o.stock);
                cmd.Parameters.AddWithValue("@stockMinimo", o.stockMinimo);
                cmd.Parameters.AddWithValue("@idProveedor", o.idProveedor);
                cmd.Parameters.AddWithValue("@estMaterial", o.estMaterial);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

       
        public Boolean DeshabilitarMaterial(entMaterial o)
        {
            using (SqlConnection cn = Conexion.Instancia.Conectar())
            using (SqlCommand cmd = new SqlCommand("spDeshabilitarMaterial", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idMaterial", o.idMaterial);
                cn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        #endregion metodos
    }
}