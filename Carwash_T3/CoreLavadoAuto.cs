using CapaEntidad;
using CapaIdentidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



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
            CargarServiciosLavado();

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

            cboxVehiculo.DisplayMember = "modelo";
            cboxVehiculo.ValueMember = "idVehiculo";

            cboxVehiculo.DataSource =
                logVehiculo.Instancia.ListarVehiculosPorCliente(idCliente);

            cboxVehiculo.SelectedIndex = -1;

            txtPlaca.Clear();
        }

        private void cboxVehiculo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxVehiculo.SelectedIndex == -1 ||
              cboxVehiculo.SelectedItem == null)
            {
                txtPlaca.Clear();
                return;
            }

            entVehiculo vehiculo = (entVehiculo)cboxVehiculo.SelectedItem;

            txtPlaca.Text = vehiculo.placa;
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
            if (cboxCliente.SelectedIndex == -1 ||
         cboxVehiculo.SelectedIndex == -1 ||
         cboxEmpleado.SelectedIndex == -1 ||
         cboxTipoLavado.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar todos los datos del servicio",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            entServicioLavado o = new entServicioLavado();

            o.fechaLavado = dtpFecContratacion.Value;
            o.idVehiculo = Convert.ToInt32(cboxVehiculo.SelectedValue);
            o.idEmpleado = Convert.ToInt32(cboxEmpleado.SelectedValue);
            o.idTipoLavado = Convert.ToInt32(cboxTipoLavado.SelectedValue);

            o.obserLavado = string.IsNullOrWhiteSpace(txtObservaciones.Text)
                ? null
                : txtObservaciones.Text.Trim();

            entTipoLavado tipo = (entTipoLavado)cboxTipoLavado.SelectedItem;
            o.precioLavado = tipo.precioLavado;

            try
            {
                bool registrado = logServicioLavado.Instancia.InsertarServicioLavado(o);

                if (registrado)
                {
                    MessageBox.Show("Servicio de lavado registrado correctamente",
                        "Registro exitoso", MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    CargarServiciosLavado();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el servicio");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al registrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        private void CargarServiciosLavado()
        {
            dgvServiciosLavado.DataSource = null;
            dgvServiciosLavado.AutoGenerateColumns = true;

            dgvServiciosLavado.DataSource =
                logServicioLavado.Instancia.ListarServicioLavado();

            // Ocultar identificadores
            dgvServiciosLavado.Columns["idRegSerLavado"].Visible = false;
            dgvServiciosLavado.Columns["idVehiculo"].Visible = false;
            dgvServiciosLavado.Columns["idEmpleado"].Visible = false;
            dgvServiciosLavado.Columns["idTipoLavado"].Visible = false;

            // Cambiar encabezados
            dgvServiciosLavado.Columns["fechaLavado"].HeaderText = "Fecha";
            dgvServiciosLavado.Columns["razonSocial"].HeaderText = "Cliente";
            dgvServiciosLavado.Columns["placa"].HeaderText = "Placa";
            dgvServiciosLavado.Columns["nombreEmpleado"].HeaderText = "Empleado";
            dgvServiciosLavado.Columns["nombreLavado"].HeaderText = "Tipo de lavado";
            dgvServiciosLavado.Columns["obserLavado"].HeaderText = "Observaciones";
            dgvServiciosLavado.Columns["precioLavado"].HeaderText = "Precio";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
    
}
