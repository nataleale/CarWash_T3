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
using CapaEntidad;

namespace Carwash_T3
{
    public partial class CoreDiagnostico : Form
    {
        public CoreDiagnostico()
        {
            InitializeComponent();
            
            this.Load += CoreDiagnostico_Load;
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            btnRegistrarDiagnostico.Click += btnRegistrarDiagnostico_Click;
            btnLimpiarDiagnostico.Click += btnLimpiarDiagnostico_Click;
        }

        private void CoreDiagnostico_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarMecanicos();
            CargarDiagnosticosEnCombo();
            LimpiarCamposDiagnostico();
        }

        private void CargarClientes()
        {
            try
            {
                var listaClientes = logCliente.Instancia.ListarCliente()
                    .Where(c => c.estCliente)
                    .ToList();

                cboCliente.DataSource = null;
                cboCliente.DisplayMember = "razonSocial";
                cboCliente.ValueMember = "idCliente";
                cboCliente.DataSource = listaClientes;
                cboCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarMecanicos()
        {
            try
            {
                
                var listaEmpleados = logEmpleado.Instancia.ListarEmpleado()
                    .Where(emp => emp.estEmpleado)
                    .ToList();

                cboMecanico.DataSource = null;
                cboMecanico.DisplayMember = "nombreCompleto";
                cboMecanico.ValueMember = "idEmpleado";
                cboMecanico.DataSource = listaEmpleados;
                cboMecanico.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mecánicos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarVehiculosPorCliente(int idCliente)
        {
            try
            {
                var listaVehiculos = logVehiculo.Instancia.ListarVehiculo()
                    .Where(v => v.estVehiculo && v.idCliente == idCliente)
                    .Select(v => new
                    {
                        idVehiculo = v.idVehiculo,
                        descripcion = $"{v.placa} - {v.marca} {v.modelo}"
                    })
                    .ToList();

                cboVehiculo.DataSource = null;
                cboVehiculo.DisplayMember = "descripcion";
                cboVehiculo.ValueMember = "idVehiculo";
                cboVehiculo.DataSource = listaVehiculos;
                cboVehiculo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar vehículos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarDiagnosticosEnCombo()
        {
            try
            {
                DataTable dt = logDiagnostico.Instancia.Listar();
                if (dt != null && dt.Rows.Count > 0)
                {
                    cboDiagnostico.DataSource = dt;
                   
                    cboDiagnostico.ValueMember = dt.Columns[0].ColumnName;
                    cboDiagnostico.DisplayMember = dt.Columns.Count > 1 ? dt.Columns[1].ColumnName : dt.Columns[0].ColumnName;
                    cboDiagnostico.SelectedIndex = -1;
                }
            }
            catch
            {
               
            }
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCliente.SelectedValue != null && int.TryParse(cboCliente.SelectedValue.ToString(), out int idCliente))
            {
                CargarVehiculosPorCliente(idCliente);
            }
            else
            {
                cboVehiculo.DataSource = null;
            }
        }

        private void btnRegistrarDiagnostico_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboCliente.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cboVehiculo.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un vehículo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cboMecanico.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un mecánico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtFallas.Text))
                {
                    MessageBox.Show("Ingrese las fallas identificadas.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFallas.Focus();
                    return;
                }
                if (!decimal.TryParse(txtCosto.Text.Trim(), out decimal costo) || costo < 0)
                {
                    MessageBox.Show("Ingrese un costo de diagnóstico válido (ej. 50.00).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCosto.Focus();
                    return;
                }

                entDiagnostico diag = new entDiagnostico
                {
                    idVehiculo = Convert.ToInt32(cboVehiculo.SelectedValue),
                    idEmpleado = Convert.ToInt32(cboMecanico.SelectedValue),
                    fallas = txtFallas.Text.Trim(),
                    observaciones = txtObs.Text.Trim(),
                    costo = costo
                };

                int idGenerado = logDiagnostico.Instancia.Registrar(diag);

                if (idGenerado > 0)
                {
                    MessageBox.Show($"Diagnóstico registrado correctamente (N° {idGenerado}).", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCamposDiagnostico();
                    CargarDiagnosticosEnCombo();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el diagnóstico.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (ApplicationException appEx)
            {
                MessageBox.Show(appEx.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al registrar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarDiagnostico_Click(object sender, EventArgs e)
        {
            LimpiarCamposDiagnostico();
        }

        private void LimpiarCamposDiagnostico()
        {
            cboCliente.SelectedIndex = -1;
            cboVehiculo.DataSource = null;
            cboMecanico.SelectedIndex = -1;
            txtFallas.Clear();
            txtObs.Clear();
            txtCosto.Clear();
        }
    }
}