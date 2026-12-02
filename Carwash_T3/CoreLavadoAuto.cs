using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogica;
using CapaIdentidad;



namespace Carwash_T3
{
    public partial class CoreLavadoAuto : Form
    {


        public CoreLavadoAuto()
        {
            InitializeComponent();
        }

        private void CoreLavadoAuto_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarEmpleados();
            CargarTiposLavado();
            
        }

        private void CargarClientes()
        {
            cboxCliente.DataSource = null;

            cboxCliente.DataSource = logCliente.Instancia.ListarCliente();

            cboxCliente.DisplayMember = "razonSocial";
            cboxCliente.ValueMember = "idCliente";
            cboxCliente.SelectedIndex = -1;
        }

        private void CargarEmpleados()
        {
            cboxEmpleado.DataSource = null;

            cboxEmpleado.DisplayMember = "nombreCompleto";
            cboxEmpleado.ValueMember = "idEmpleado";

            cboxEmpleado.DataSource = logEmpleado.Instancia.ListarEmpleado();

            cboxEmpleado.SelectedIndex = -1;
        }

        private void CargarTiposLavado()
        {
            cboxTipoLavado.DataSource = null;

            cboxTipoLavado.DisplayMember = "nombreLavado";
            cboxTipoLavado.ValueMember = "idTipoLavado";

            cboxTipoLavado.DataSource = logTipoLavado.Instancia.ListarTipoLavado();

            cboxTipoLavado.SelectedIndex = -1;
        }

        private void cboxTipoLavado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxTipoLavado.SelectedIndex == -1 ||
                cboxTipoLavado.SelectedItem == null)
            {
                txtPrecio.Clear();
                return;
            }

            entTipoLavado tipo = (entTipoLavado)cboxTipoLavado.SelectedItem;

            txtPrecio.Text = tipo.precioLavado.ToString("0.00");

        }

        private void CargarVehiculos(int idCliente)
        {
            cboxVehiculo.DataSource = null;

            cboxVehiculo.DisplayMember = "placa";
            cboxVehiculo.ValueMember = "idVehiculo";

            cboxVehiculo.DataSource =
                logVehiculo.Instancia.ListarVehiculosPorCliente(idCliente);

            cboxVehiculo.SelectedIndex = -1;
        }

        private void cboxVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboxCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxCliente.SelectedIndex == -1 ||
                 cboxCliente.SelectedValue == null)
            {
                cboxVehiculo.DataSource = null;
                return;
            }

            int idCliente;

            if (!int.TryParse(cboxCliente.SelectedValue.ToString(), out idCliente))
            {
                return;
            }

            CargarVehiculos(idCliente);
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar selección de datos
            if (cboxCliente.SelectedIndex == -1 ||
                cboxVehiculo.SelectedIndex == -1 ||
                cboxEmpleado.SelectedIndex == -1 ||
                cboxTipoLavado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar todos los datos del servicio",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear objeto de servicio
            entServicioLavado o = new entServicioLavado();

            o.fechaLavado = dtpFecContratacion.Value;
            o.idVehiculo = Convert.ToInt32(cboxVehiculo.SelectedValue);
            o.idEmpleado = Convert.ToInt32(cboxEmpleado.SelectedValue);
            o.idTipoLavado = Convert.ToInt32(cboxTipoLavado.SelectedValue);
            o.obserLavado = string.IsNullOrWhiteSpace(txtObservaciones.Text)
                            ? null
                            : txtObservaciones.Text.Trim();

            // Obtener precio del tipo de lavado
            entTipoLavado tipo = (entTipoLavado)cboxTipoLavado.SelectedItem;
            o.precioLavado = tipo.precioLavado;

            // Registrar en SQL Server
            bool registrado = logServicioLavado.Instancia.InsertarServicioLavado(o);

            if (registrado)
            {
                MessageBox.Show("Servicio de lavado registrado correctamente",
                    "Registro exitoso", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo registrar el servicio",
                    "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }




        }


        private void Limpiar()
        {
            cboxCliente.SelectedIndex = -1;
            cboxVehiculo.DataSource = null;

            cboxEmpleado.SelectedIndex = -1;
            cboxTipoLavado.SelectedIndex = -1;

            txtPrecio.Clear();
            txtObservaciones.Clear();

            dtpFecContratacion.Value = DateTime.Now;
        }
    }
    
}
