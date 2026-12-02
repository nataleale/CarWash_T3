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
    public partial class MantenedorMaterial : Form
    {
        private bool esNuevo;
        public MantenedorMaterial()
        {
            InitializeComponent();
            CargarCombos();
            listarMaterial();
            grpDatos.Enabled = false;
            ActualizarBotones(false);
        }

        private void CargarCombos()
        {
            cboIdProveedor.DisplayMember = "razonSocial";
            cboIdProveedor.ValueMember = "idProveedor";
            cboIdProveedor.DataSource = logProveedor.Instancia.ListarProveedor();
            cboIdProveedor.SelectedIndex = -1;
        }

        public void listarMaterial()
        {
            dgvMaterial.DataSource = null;
            dgvMaterial.DataSource = logMaterial.Instancia.ListarMaterial();
            ConfigurarColumnas();
            Limpiar();
        }

        private void ConfigurarColumnas()
        {
            Col("idMaterial", "Código");
            Col("nombre", "Nombre");
            Col("descripcion", "Descripción");
            Col("unidadMedida", "Unidad de medida");
            Col("categoria", "Categoría");
            Col("precioCompra", "Precio compra");
            Col("precioVenta", "Precio venta");
            Col("stock", "Stock");
            Col("stockMinimo", "Stock mínimo");
            Col("idProveedor", "Código proveedor", false);
            Col("estMaterial", "Activo");
            Col("proveedorNombre", "Proveedor");
        }

        private void Col(string nombre, string titulo, bool visible = true)
        {
            if (dgvMaterial.Columns.Contains(nombre))
            {
                dgvMaterial.Columns[nombre].HeaderText = titulo;
                dgvMaterial.Columns[nombre].Visible = visible;
            }
        }

        private void MantenedorMaterial_Load(object sender, EventArgs e)
        {
            
            
        }

        private void MostrarEnControles(entMaterial o)
        {
            txtIdMaterial.Text = o.idMaterial.ToString();
            txtNombre.Text = o.nombre;
            txtDescripcion.Text = o.descripcion;

            cboUnidadMedida.SelectedItem = o.unidadMedida;
            cboCategoria.SelectedItem = o.categoria;

            txtPrecioCompra.Text = o.precioCompra.ToString();
            txtPrecioVenta.Text = o.precioVenta.ToString();
            txtStock.Text = o.stock.ToString();
            txtStockMinimo.Text = o.stockMinimo.ToString();

            cboIdProveedor.SelectedValue = o.idProveedor;
            chkEstadoMaterial.Checked = o.estMaterial;
        }

        private void ActualizarBotones(bool editando)
        {
            btnNuevo.Enabled = !editando;
            btnEditar.Enabled = !editando;
            btnDeshabilitar.Enabled = !editando;
            btnGuardar.Enabled = editando;
            btnCancelar.Enabled = editando;
            dgvMaterial.Enabled = !editando;
        }

        private void Aviso(string mensaje, Control c)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            c.Focus();
        }

        private bool TryObtener(out entMaterial o)
        {
            o = null;
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { Aviso("Ingrese: Nombre.", txtNombre); return false; }
            if (cboUnidadMedida.SelectedItem == null) { Aviso("Seleccione: Unidad de medida.", cboUnidadMedida); return false; }
            if (cboCategoria.SelectedItem == null) { Aviso("Seleccione: Categoría.", cboCategoria); return false; }
            decimal v_precioCompra;
            if (!decimal.TryParse(txtPrecioCompra.Text.Trim(), out v_precioCompra) || v_precioCompra < 0) { Aviso("Precio compra debe ser un monto válido.", txtPrecioCompra); return false; }
            decimal v_precioVenta;
            if (!decimal.TryParse(txtPrecioVenta.Text.Trim(), out v_precioVenta) || v_precioVenta < 0) { Aviso("Precio venta debe ser un monto válido.", txtPrecioVenta); return false; }
            int v_stock;
            if (!int.TryParse(txtStock.Text.Trim(), out v_stock) || v_stock < 0) { Aviso("Stock debe ser un número entero válido.", txtStock); return false; }
            int v_stockMinimo;
            if (!int.TryParse(txtStockMinimo.Text.Trim(), out v_stockMinimo) || v_stockMinimo < 0) { Aviso("Stock mínimo debe ser un número entero válido.", txtStockMinimo); return false; }
            if (cboIdProveedor.SelectedValue == null) { Aviso("Seleccione: Proveedor.", cboIdProveedor); return false; }

            o = new entMaterial();
            o.idMaterial = string.IsNullOrWhiteSpace(txtIdMaterial.Text) ? 0 : int.Parse(txtIdMaterial.Text);
            o.nombre = txtNombre.Text.Trim();
            o.descripcion = txtDescripcion.Text.Trim();
            o.unidadMedida = cboUnidadMedida.SelectedItem.ToString();
            o.categoria = cboCategoria.SelectedItem.ToString();
            o.precioCompra = v_precioCompra;
            o.precioVenta = v_precioVenta;
            o.stock = v_stock;
            o.stockMinimo = v_stockMinimo;
            o.idProveedor = Convert.ToInt32(cboIdProveedor.SelectedValue);
            o.estMaterial = chkEstadoMaterial.Checked;
            return true;
        }

        

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            esNuevo = true;
            Limpiar();
            grpDatos.Enabled = true;
            ActualizarBotones(true);
            txtNombre.Focus();
        }

        
        private void Limpiar()
        {
            txtIdMaterial.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            cboUnidadMedida.SelectedIndex = -1;
            cboCategoria.SelectedIndex = -1;
            txtPrecioCompra.Text = "";
            txtPrecioVenta.Text = "";
            txtStock.Text = "";
            txtStockMinimo.Text = "";
            cboIdProveedor.SelectedIndex = -1;
            chkEstadoMaterial.Checked = true;
        }

        private void dgvMateriales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Limpiar();
            grpDatos.Enabled = false;
            ActualizarBotones(false);
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdMaterial.Text))
            {
                MessageBox.Show("Seleccione un registro de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Desea deshabilitar este registro?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                entMaterial o = new entMaterial();
                o.idMaterial = int.Parse(txtIdMaterial.Text);
                logMaterial.Instancia.DeshabilitarMaterial(o);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            grpDatos.Enabled = false;
            listarMaterial();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdMaterial.Text))
            {
                MessageBox.Show("Seleccione un registro de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            esNuevo = false;
            grpDatos.Enabled = true;
            ActualizarBotones(true);
        }

        private void dgvMateriales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            dgvMateriales_CellClick(sender, e);
            btnEditar_Click(sender, e);
        }

        private void dgvMateriales_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            entMaterial o = dgvMaterial.Rows[e.RowIndex].DataBoundItem as entMaterial;
            if (o != null) MostrarEnControles(o);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            entMaterial o;

            if (!TryObtener(out o))
                return;

            try
            {
                bool resultado = esNuevo
                    ? logMaterial.Instancia.InsertaMaterial(o)
                    : logMaterial.Instancia.EditaMaterial(o);

                if (!resultado)
                {
                    MessageBox.Show(
                        "No se pudo guardar el material.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                MessageBox.Show(
                    "Material guardado correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                grpDatos.Enabled = false;
                ActualizarBotones(false);

                listarMaterial();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al guardar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}