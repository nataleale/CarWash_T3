using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaLogica;
using CapaIdentidad;
using System.Data.SqlClient;

namespace Carwash_T3
{
    public partial class CoreDiagnostico : Form
    {
        private readonly List<entDetalleItem> _detalleCotizacion = new List<entDetalleItem>();
        private List<entMaterial> _materialesCache = new List<entMaterial>();
        private DataTable _serviciosCache = new DataTable();
        private bool _cargando;
        private DataTable _diagnosticosTable;
        private decimal _costoDiagnosticoActual = 0m;

        public CoreDiagnostico()
        {
            InitializeComponent();

            // El evento Load ya está conectado en el diseñador.
            foreach (var grilla in new[] { dgvItems, dgvCotizaciones, dgvDetalleCotizacion })
            {
                grilla.ReadOnly = true;
                grilla.AllowUserToAddRows = false;
                grilla.AllowUserToDeleteRows = false;
                grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grilla.MultiSelect = false;
            }
            txtFallas.MaxLength = 500;
            txtObs.MaxLength = 500;

            // Diagnóstico
            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            btnRegistrarDiagnostico.Click += btnRegistrarDiagnostico_Click;
            btnLimpiarDiagnostico.Click += btnLimpiarDiagnostico_Click;

            // Cotización
            cboDiagnostico.SelectedIndexChanged += cboDiagnostico_SelectedIndexChanged;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            cboItem.SelectedIndexChanged += cboItem_SelectedIndexChanged;
            btnAgregarItem.Click += btnAgregarItem_Click;
            btnQuitarItem.Click += btnQuitarItem_Click;
            btnRegistrarCotizacion.Click += btnRegistrarCotizacion_Click;
            btnLimpiarCotizacion.Click += btnLimpiarCotizacion_Click;

            // Estado y grilla de cotizaciones
            cboFiltro.SelectedIndexChanged += cboFiltro_SelectedIndexChanged;
            dgvCotizaciones.SelectionChanged += dgvCotizaciones_SelectionChanged;
            btnAcepta.Click += btnAcepta_Click;
            btnRechaza.Click += btnRechaza_Click;
        }

        private void CoreDiagnostico_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarMecanicos();
            CargarDiagnosticosEnCombo();
            CargarTiposItem();
            CargarCatalogosItem();
            CargarFiltrosEstado();
            LimpiarCamposDiagnostico();
            LimpiarCamposCotizacion();
            CargarCotizaciones();
        }

        #region Diagnostico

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
                    .Where(emp => emp.estEmpleado &&
                        (string.Equals(emp.cargo, "Mecánico", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(emp.cargo, "Mecanico", StringComparison.OrdinalIgnoreCase)))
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
                if (!TryParseDecimal(txtCosto.Text, out decimal costo) || costo < 0)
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

        #endregion

        #region Cotizacion

        private void CargarDiagnosticosEnCombo()
        {
            try
            {
                DataTable dt = logDiagnostico.Instancia.Listar();
                if (dt != null && dt.Columns.Contains("cotizado"))
                {
                    for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        if (dt.Rows[i]["cotizado"].ToString() == "Si") dt.Rows.RemoveAt(i);
                }
                _diagnosticosTable = dt;

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (!dt.Columns.Contains("etiquetaDiagnostico"))
                    {
                        dt.Columns.Add("etiquetaDiagnostico", typeof(string));
                        foreach (DataRow row in dt.Rows)
                        {
                            string id = row["idDiagnostico"].ToString();
                            string placa = dt.Columns.Contains("placa") ? row["placa"].ToString() : "";
                            string cliente = dt.Columns.Contains("cliente") ? row["cliente"].ToString() : "";
                            string costo = dt.Columns.Contains("costo") ? row["costo"].ToString() : "0.00";
                            row["etiquetaDiagnostico"] = $"#{id} | {placa} - {cliente} (S/ {costo})";
                        }
                    }

                    cboDiagnostico.DataSource = null;
                    cboDiagnostico.ValueMember = "idDiagnostico";
                    cboDiagnostico.DisplayMember = "etiquetaDiagnostico";
                    cboDiagnostico.DataSource = dt;
                    cboDiagnostico.SelectedIndex = -1;
                }
                else
                {
                    cboDiagnostico.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar diagnósticos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTiposItem()
        {
            cboTipo.Items.Clear();
            cboTipo.Items.Add("Material");
            cboTipo.Items.Add("Servicio");
            cboTipo.SelectedIndex = -1;
        }

        private void CargarCatalogosItem()
        {
            try
            {
                _materialesCache = logMaterial.Instancia.ListarMaterial()
                    .Where(m => m.estMaterial)
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar materiales: " + ex.Message);
            }

            try
            {
                _serviciosCache = logCotizacion.Instancia.ListarServicios();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar servicios: " + ex.Message);
            }
        }

        private void cboDiagnostico_SelectedIndexChanged(object sender, EventArgs e)
        {
            _costoDiagnosticoActual = 0m;

            if (cboDiagnostico.SelectedValue != null && int.TryParse(cboDiagnostico.SelectedValue.ToString(), out int idDiag) && _diagnosticosTable != null)
            {
                DataRow fila = _diagnosticosTable.AsEnumerable()
                    .FirstOrDefault(r => Convert.ToInt32(r["idDiagnostico"]) == idDiag);

                if (fila != null && _diagnosticosTable.Columns.Contains("costo"))
                {
                    _costoDiagnosticoActual = Convert.ToDecimal(fila["costo"]);
                }
            }

            ActualizarTotalesCotizacion();
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cboTipo.SelectedItem?.ToString();
            txtPrecio.Clear();
            cboItem.DataSource = null;

            if (tipo == "Material")
            {
                cboItem.DisplayMember = "nombre";
                cboItem.ValueMember = "idMaterial";
                cboItem.DataSource = _materialesCache;
                cboItem.SelectedIndex = -1;
            }
            else if (tipo == "Servicio")
            {
                if (!_serviciosCache.Columns.Contains("idServicio")) return;
                cboItem.DisplayMember = "nombre";
                cboItem.ValueMember = "idServicio";
                cboItem.DataSource = _serviciosCache;
                cboItem.SelectedIndex = -1;
            }
        }

        private void cboItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboItem.SelectedItem == null) return;

            string tipo = cboTipo.SelectedItem?.ToString();
            if (tipo == "Material" && cboItem.SelectedItem is entMaterial mat)
            {
                txtPrecio.Text = mat.precioVenta.ToString("0.00");
            }
            else if (tipo == "Servicio" && cboItem.SelectedItem is DataRowView serv)
            {
                txtPrecio.Text = Convert.ToDecimal(serv["precio"]).ToString("0.00");
            }
        }

        private void btnAgregarItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboDiagnostico.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un diagnóstico primero.");
                    return;
                }
                string tipo = cboTipo.SelectedItem?.ToString();
                if (string.IsNullOrWhiteSpace(tipo) || cboItem.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione el tipo y el ítem.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int cantidad = (int)nudCantidad.Value;
                if (cantidad <= 0)
                {
                    MessageBox.Show("La cantidad debe ser mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryParseDecimal(txtPrecio.Text, out decimal precio) || precio < 0)
                {
                    MessageBox.Show("Ingrese un precio unitario válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                entDetalleItem item = new entDetalleItem
                {
                    cantidad = cantidad,
                    precioUnitario = precio
                };

                if (tipo == "Material" && cboItem.SelectedItem is entMaterial mat)
                {
                    item.idMaterial = mat.idMaterial;
                    item.idServicio = null;
                    item.descripcion = mat.nombre;
                }
                else if (tipo == "Servicio" && cboItem.SelectedItem is DataRowView serv)
                {
                    item.idServicio = Convert.ToInt32(serv["idServicio"]);
                    item.idMaterial = null;
                    item.descripcion = serv["nombre"].ToString();
                }
                else
                {
                    MessageBox.Show("No se pudo identificar el ítem seleccionado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _detalleCotizacion.Add(item);
                RefrescarGrillaItems();
                ActualizarTotalesCotizacion();

                nudCantidad.Value = 1;
                cboItem.SelectedIndex = -1;
                txtPrecio.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar ítem: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuitarItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || dgvItems.CurrentRow.Index < 0) return;

            int idx = dgvItems.CurrentRow.Index;
            if (idx < _detalleCotizacion.Count)
            {
                _detalleCotizacion.RemoveAt(idx);
                RefrescarGrillaItems();
                ActualizarTotalesCotizacion();
            }
        }

        private void RefrescarGrillaItems()
        {
            var filas = _detalleCotizacion.Select(d => new
            {
                Tipo = d.idMaterial.HasValue ? "Material" : "Servicio",
                Descripcion = d.descripcion,
                Cantidad = d.cantidad,
                PrecioUnitario = d.precioUnitario,
                Subtotal = d.cantidad * d.precioUnitario
            }).ToList();

            dgvItems.DataSource = null;
            dgvItems.DataSource = filas;
        }

        private void ActualizarTotalesCotizacion()
        {
            decimal totalItems = _detalleCotizacion.Sum(d => d.cantidad * d.precioUnitario);
            decimal totalGeneral = _costoDiagnosticoActual + totalItems;

            lblTotalItems.Text = $"Total: {totalItems:0.00}";
            lblResumen.Text = $"Diagnóstico: S/ {_costoDiagnosticoActual:0.00}  +  Trabajos y materiales: S/ {totalItems:0.00}  =  Total: S/ {totalGeneral:0.00}";
        }

        private void btnRegistrarCotizacion_Click(object sender, EventArgs e)
        {
            try
            {
                int idDiagnostico = cboDiagnostico.SelectedValue != null && int.TryParse(cboDiagnostico.SelectedValue.ToString(), out int idD)
                    ? idD
                    : 0;

                entCotizacion cot = new entCotizacion
                {
                    idDiagnostico = idDiagnostico,
                    detalle = _detalleCotizacion.ToList()
                };

                int idGenerado = logCotizacion.Instancia.Registrar(cot);

                if (idGenerado > 0)
                {
                    MessageBox.Show($"Cotización registrada correctamente (N° {idGenerado}).", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCamposCotizacion();
                    CargarDiagnosticosEnCombo();
                    CargarCotizaciones();
                }
            }
            catch (ApplicationException appEx)
            {
                MessageBox.Show(appEx.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cotización: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarCotizacion_Click(object sender, EventArgs e)
        {
            LimpiarCamposCotizacion();
        }

        private void LimpiarCamposCotizacion()
        {
            cboDiagnostico.SelectedIndex = -1;
            cboTipo.SelectedIndex = -1;
            cboItem.DataSource = null;
            nudCantidad.Value = 1;
            txtPrecio.Clear();
            _detalleCotizacion.Clear();
            _costoDiagnosticoActual = 0m;
            RefrescarGrillaItems();
            ActualizarTotalesCotizacion();
        }

        #endregion

        #region Estado y Cotizaciones

        private void CargarFiltrosEstado()
        {
            cboFiltro.Items.Clear();
            cboFiltro.Items.Add("Todos");
            cboFiltro.Items.Add("Pendiente");
            cboFiltro.Items.Add("Aceptada");
            cboFiltro.Items.Add("Rechazada");
            cboFiltro.SelectedIndex = 0;
        }

        private void cboFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCotizaciones();
        }

        private void CargarCotizaciones()
        {
            try
            {
                string seleccion = cboFiltro.SelectedItem?.ToString();
                string estadoFiltro = (string.IsNullOrWhiteSpace(seleccion) || seleccion == "Todos") ? null : seleccion;

                DataTable dt = logCotizacion.Instancia.Listar(estadoFiltro);
                _cargando = true;
                try
                {
                    dgvCotizaciones.DataSource = null;
                    dgvCotizaciones.DataSource = dt;
                }
                finally { _cargando = false; }

                if (dt != null && dt.Rows.Count > 0)
                {
                    int idCot = Convert.ToInt32(dt.Rows[0]["idCotizacion"]);
                    CargarDetalleCotizacion(idCot);
                }
                else
                {
                    dgvDetalleCotizacion.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al listar cotizaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvCotizaciones_SelectionChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            if (dgvCotizaciones.Columns.Contains("idCotizacion") && dgvCotizaciones.CurrentRow != null && !dgvCotizaciones.CurrentRow.IsNewRow)
            {
                if (int.TryParse(dgvCotizaciones.CurrentRow.Cells["idCotizacion"].Value?.ToString(), out int idCot))
                {
                    CargarDetalleCotizacion(idCot);
                }
            }
        }

        private void CargarDetalleCotizacion(int idCotizacion)
        {
            try
            {
                DataTable dtDetalle = logCotizacion.Instancia.Detalle(idCotizacion);
                dgvDetalleCotizacion.DataSource = null;
                dgvDetalleCotizacion.DataSource = dtDetalle;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar detalle de cotización: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAcepta_Click(object sender, EventArgs e)
        {
            ResponderCotizacionSeleccionada(true);
        }

        private void btnRechaza_Click(object sender, EventArgs e)
        {
            ResponderCotizacionSeleccionada(false);
        }

        private void ResponderCotizacionSeleccionada(bool aceptada)
        {
            try
            {
                if (dgvCotizaciones.CurrentRow == null || !dgvCotizaciones.Columns.Contains("idCotizacion") || dgvCotizaciones.CurrentRow.IsNewRow)
                {
                    MessageBox.Show("Seleccione una cotización de la lista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(dgvCotizaciones.CurrentRow.Cells["idCotizacion"].Value?.ToString(), out int idCot))
                {
                    MessageBox.Show("No se pudo obtener el ID de la cotización.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dgvCotizaciones.Columns.Contains("estado") &&
                    Convert.ToString(dgvCotizaciones.CurrentRow.Cells["estado"].Value) != "Pendiente")
                {
                    MessageBox.Show("La cotización ya fue respondida.");
                    return;
                }
                logCotizacion.Instancia.Responder(idCot, aceptada);
                MessageBox.Show(aceptada ? "Cotización marcada como Aceptada." : "Cotización marcada como Rechazada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarCotizaciones();
            }
            catch (ApplicationException appEx)
            {
                MessageBox.Show(appEx.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estado de cotización: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        private bool TryParseDecimal(string texto, out decimal valor)
        {
            string limpio = (texto ?? "").Trim().Replace(',', '.');
            return decimal.TryParse(limpio, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out valor);
        }
    }
}