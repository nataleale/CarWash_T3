namespace Carwash_T3
{
    partial class CoreDiagnostico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtObs = new System.Windows.Forms.TextBox();
            this.txtFallas = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.btnRegistrarDiagnostico = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbDiagnostico = new System.Windows.Forms.GroupBox();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.cboVehiculo = new System.Windows.Forms.ComboBox();
            this.cboMecanico = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCosto = new System.Windows.Forms.TextBox();
            this.btnLimpiarDiagnostico = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cboDiagnostico = new System.Windows.Forms.ComboBox();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboItem = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.btnAgregarItem = new System.Windows.Forms.Button();
            this.btnQuitarItem = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblTotalItems = new System.Windows.Forms.Label();
            this.btnLimpiarCotizacion = new System.Windows.Forms.Button();
            this.btnRegistrarCotizacion = new System.Windows.Forms.Button();
            this.lblResumen = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.cboFiltro = new System.Windows.Forms.ComboBox();
            this.btnAcepta = new System.Windows.Forms.Button();
            this.btnRechaza = new System.Windows.Forms.Button();
            this.dgvCotizaciones = new System.Windows.Forms.DataGridView();
            this.dgvDetalleCotizacion = new System.Windows.Forms.DataGridView();
            this.gbDiagnostico.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCotizaciones)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleCotizacion)).BeginInit();
            this.SuspendLayout();
            // 
            // txtObs
            // 
            this.txtObs.Location = new System.Drawing.Point(377, 113);
            this.txtObs.Multiline = true;
            this.txtObs.Name = "txtObs";
            this.txtObs.Size = new System.Drawing.Size(305, 92);
            this.txtObs.TabIndex = 61;
            // 
            // txtFallas
            // 
            this.txtFallas.Location = new System.Drawing.Point(19, 113);
            this.txtFallas.Multiline = true;
            this.txtFallas.Name = "txtFallas";
            this.txtFallas.Size = new System.Drawing.Size(302, 92);
            this.txtFallas.TabIndex = 60;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(728, 73);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(107, 22);
            this.txtPrecio.TabIndex = 58;
            // 
            // btnRegistrarDiagnostico
            // 
            this.btnRegistrarDiagnostico.Location = new System.Drawing.Point(743, 170);
            this.btnRegistrarDiagnostico.Name = "btnRegistrarDiagnostico";
            this.btnRegistrarDiagnostico.Size = new System.Drawing.Size(167, 35);
            this.btnRegistrarDiagnostico.TabIndex = 54;
            this.btnRegistrarDiagnostico.Text = "Registrar Diagnostico";
            this.btnRegistrarDiagnostico.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(374, 81);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(308, 18);
            this.label9.TabIndex = 50;
            this.label9.Text = "Reparaciones recomendadas y Observaciones";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(81, 18);
            this.label7.TabIndex = 48;
            this.label7.Text = "Diagnostico";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(16, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 18);
            this.label6.TabIndex = 47;
            this.label6.Text = "Fallas identificadas";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 18);
            this.label5.TabIndex = 46;
            this.label5.Text = "Tipo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 18);
            this.label3.TabIndex = 44;
            this.label3.Text = "Cliente";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(374, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 18);
            this.label2.TabIndex = 43;
            this.label2.Text = "Vehículo";
            // 
            // gbDiagnostico
            // 
            this.gbDiagnostico.Controls.Add(this.btnLimpiarDiagnostico);
            this.gbDiagnostico.Controls.Add(this.txtCosto);
            this.gbDiagnostico.Controls.Add(this.label1);
            this.gbDiagnostico.Controls.Add(this.label4);
            this.gbDiagnostico.Controls.Add(this.txtObs);
            this.gbDiagnostico.Controls.Add(this.cboMecanico);
            this.gbDiagnostico.Controls.Add(this.txtFallas);
            this.gbDiagnostico.Controls.Add(this.cboVehiculo);
            this.gbDiagnostico.Controls.Add(this.cboCliente);
            this.gbDiagnostico.Controls.Add(this.label9);
            this.gbDiagnostico.Controls.Add(this.label2);
            this.gbDiagnostico.Controls.Add(this.btnRegistrarDiagnostico);
            this.gbDiagnostico.Controls.Add(this.label3);
            this.gbDiagnostico.Controls.Add(this.label6);
            this.gbDiagnostico.Location = new System.Drawing.Point(12, 12);
            this.gbDiagnostico.Name = "gbDiagnostico";
            this.gbDiagnostico.Size = new System.Drawing.Size(1120, 238);
            this.gbDiagnostico.TabIndex = 64;
            this.gbDiagnostico.TabStop = false;
            this.gbDiagnostico.Text = "Diagnostico";
            // 
            // cboCliente
            // 
            this.cboCliente.FormattingEnabled = true;
            this.cboCliente.Location = new System.Drawing.Point(72, 27);
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(249, 24);
            this.cboCliente.TabIndex = 59;
            // 
            // cboVehiculo
            // 
            this.cboVehiculo.FormattingEnabled = true;
            this.cboVehiculo.Location = new System.Drawing.Point(440, 28);
            this.cboVehiculo.Name = "cboVehiculo";
            this.cboVehiculo.Size = new System.Drawing.Size(249, 24);
            this.cboVehiculo.TabIndex = 60;
            // 
            // cboMecanico
            // 
            this.cboMecanico.FormattingEnabled = true;
            this.cboMecanico.Location = new System.Drawing.Point(801, 29);
            this.cboMecanico.Name = "cboMecanico";
            this.cboMecanico.Size = new System.Drawing.Size(249, 24);
            this.cboMecanico.TabIndex = 61;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(727, 33);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 18);
            this.label4.TabIndex = 63;
            this.label4.Text = "Mecanico";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(727, 113);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 18);
            this.label1.TabIndex = 64;
            this.label1.Text = "Costo del Diagnostico S/.";
            // 
            // txtCosto
            // 
            this.txtCosto.Location = new System.Drawing.Point(935, 113);
            this.txtCosto.Name = "txtCosto";
            this.txtCosto.Size = new System.Drawing.Size(147, 22);
            this.txtCosto.TabIndex = 65;
            // 
            // btnLimpiarDiagnostico
            // 
            this.btnLimpiarDiagnostico.Location = new System.Drawing.Point(967, 170);
            this.btnLimpiarDiagnostico.Name = "btnLimpiarDiagnostico";
            this.btnLimpiarDiagnostico.Size = new System.Drawing.Size(115, 35);
            this.btnLimpiarDiagnostico.TabIndex = 66;
            this.btnLimpiarDiagnostico.Text = "Limpiar";
            this.btnLimpiarDiagnostico.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblResumen);
            this.groupBox2.Controls.Add(this.btnRegistrarCotizacion);
            this.groupBox2.Controls.Add(this.btnLimpiarCotizacion);
            this.groupBox2.Controls.Add(this.lblTotalItems);
            this.groupBox2.Controls.Add(this.dgvItems);
            this.groupBox2.Controls.Add(this.btnQuitarItem);
            this.groupBox2.Controls.Add(this.btnAgregarItem);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.nudCantidad);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.cboItem);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.cboTipo);
            this.groupBox2.Controls.Add(this.cboDiagnostico);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtPrecio);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(12, 256);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1120, 322);
            this.groupBox2.TabIndex = 65;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Cotizacion";
            // 
            // cboDiagnostico
            // 
            this.cboDiagnostico.FormattingEnabled = true;
            this.cboDiagnostico.Location = new System.Drawing.Point(93, 26);
            this.cboDiagnostico.Name = "cboDiagnostico";
            this.cboDiagnostico.Size = new System.Drawing.Size(589, 24);
            this.cboDiagnostico.TabIndex = 67;
            // 
            // cboTipo
            // 
            this.cboTipo.FormattingEnabled = true;
            this.cboTipo.Location = new System.Drawing.Point(48, 67);
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(159, 24);
            this.cboTipo.TabIndex = 67;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(224, 67);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 18);
            this.label8.TabIndex = 68;
            this.label8.Text = "Item";
            // 
            // cboItem
            // 
            this.cboItem.FormattingEnabled = true;
            this.cboItem.Location = new System.Drawing.Point(270, 66);
            this.cboItem.Name = "cboItem";
            this.cboItem.Size = new System.Drawing.Size(216, 24);
            this.cboItem.TabIndex = 69;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(503, 70);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(64, 18);
            this.label10.TabIndex = 70;
            this.label10.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(573, 69);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(80, 22);
            this.nudCantidad.TabIndex = 71;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(676, 70);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 18);
            this.label11.TabIndex = 72;
            this.label11.Text = "Precio";
            // 
            // btnAgregarItem
            // 
            this.btnAgregarItem.Location = new System.Drawing.Point(852, 67);
            this.btnAgregarItem.Name = "btnAgregarItem";
            this.btnAgregarItem.Size = new System.Drawing.Size(96, 35);
            this.btnAgregarItem.TabIndex = 67;
            this.btnAgregarItem.Text = "Agregar";
            this.btnAgregarItem.UseVisualStyleBackColor = true;
            // 
            // btnQuitarItem
            // 
            this.btnQuitarItem.Location = new System.Drawing.Point(986, 69);
            this.btnQuitarItem.Name = "btnQuitarItem";
            this.btnQuitarItem.Size = new System.Drawing.Size(96, 35);
            this.btnQuitarItem.TabIndex = 73;
            this.btnQuitarItem.Text = "Quitar";
            this.btnQuitarItem.UseVisualStyleBackColor = true;
            // 
            // dgvItems
            // 
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(19, 110);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.RowTemplate.Height = 24;
            this.dgvItems.Size = new System.Drawing.Size(1063, 125);
            this.dgvItems.TabIndex = 74;
            // 
            // lblTotalItems
            // 
            this.lblTotalItems.AutoSize = true;
            this.lblTotalItems.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalItems.Location = new System.Drawing.Point(892, 238);
            this.lblTotalItems.Name = "lblTotalItems";
            this.lblTotalItems.Size = new System.Drawing.Size(80, 18);
            this.lblTotalItems.TabIndex = 75;
            this.lblTotalItems.Text = "Total: 0.00";
            // 
            // btnLimpiarCotizacion
            // 
            this.btnLimpiarCotizacion.Location = new System.Drawing.Point(967, 275);
            this.btnLimpiarCotizacion.Name = "btnLimpiarCotizacion";
            this.btnLimpiarCotizacion.Size = new System.Drawing.Size(115, 35);
            this.btnLimpiarCotizacion.TabIndex = 67;
            this.btnLimpiarCotizacion.Text = "Limpiar";
            this.btnLimpiarCotizacion.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarCotizacion
            // 
            this.btnRegistrarCotizacion.Location = new System.Drawing.Point(743, 275);
            this.btnRegistrarCotizacion.Name = "btnRegistrarCotizacion";
            this.btnRegistrarCotizacion.Size = new System.Drawing.Size(167, 35);
            this.btnRegistrarCotizacion.TabIndex = 67;
            this.btnRegistrarCotizacion.Text = "Registrar Cotizacion";
            this.btnRegistrarCotizacion.UseVisualStyleBackColor = true;
            // 
            // lblResumen
            // 
            this.lblResumen.AutoSize = true;
            this.lblResumen.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResumen.Location = new System.Drawing.Point(16, 275);
            this.lblResumen.Name = "lblResumen";
            this.lblResumen.Size = new System.Drawing.Size(492, 18);
            this.lblResumen.TabIndex = 76;
            this.lblResumen.Text = "Diagnóstico: S/ 0.00  +  Trabajos y materiales: S/ 0.00  =  Total: S/ 0.00";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(18, 597);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(52, 18);
            this.label12.TabIndex = 66;
            this.label12.Text = "Estado";
            // 
            // cboFiltro
            // 
            this.cboFiltro.FormattingEnabled = true;
            this.cboFiltro.Location = new System.Drawing.Point(76, 597);
            this.cboFiltro.Name = "cboFiltro";
            this.cboFiltro.Size = new System.Drawing.Size(153, 24);
            this.cboFiltro.TabIndex = 67;
            // 
            // btnAcepta
            // 
            this.btnAcepta.Location = new System.Drawing.Point(260, 591);
            this.btnAcepta.Name = "btnAcepta";
            this.btnAcepta.Size = new System.Drawing.Size(145, 35);
            this.btnAcepta.TabIndex = 77;
            this.btnAcepta.Text = "Cliente Acepta";
            this.btnAcepta.UseVisualStyleBackColor = true;
            // 
            // btnRechaza
            // 
            this.btnRechaza.Location = new System.Drawing.Point(412, 590);
            this.btnRechaza.Name = "btnRechaza";
            this.btnRechaza.Size = new System.Drawing.Size(143, 35);
            this.btnRechaza.TabIndex = 78;
            this.btnRechaza.Text = "Cliente Rechaza";
            this.btnRechaza.UseVisualStyleBackColor = true;
            // 
            // dgvCotizaciones
            // 
            this.dgvCotizaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCotizaciones.Location = new System.Drawing.Point(21, 637);
            this.dgvCotizaciones.Name = "dgvCotizaciones";
            this.dgvCotizaciones.RowHeadersWidth = 51;
            this.dgvCotizaciones.RowTemplate.Height = 24;
            this.dgvCotizaciones.Size = new System.Drawing.Size(1073, 126);
            this.dgvCotizaciones.TabIndex = 79;
            // 
            // dgvDetalleCotizacion
            // 
            this.dgvDetalleCotizacion.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalleCotizacion.Location = new System.Drawing.Point(21, 782);
            this.dgvDetalleCotizacion.Name = "dgvDetalleCotizacion";
            this.dgvDetalleCotizacion.RowHeadersWidth = 51;
            this.dgvDetalleCotizacion.RowTemplate.Height = 24;
            this.dgvDetalleCotizacion.Size = new System.Drawing.Size(1073, 109);
            this.dgvDetalleCotizacion.TabIndex = 80;
            // 
            // CoreDiagnostico
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1144, 913);
            this.Controls.Add(this.dgvDetalleCotizacion);
            this.Controls.Add(this.dgvCotizaciones);
            this.Controls.Add(this.btnRechaza);
            this.Controls.Add(this.btnAcepta);
            this.Controls.Add(this.cboFiltro);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbDiagnostico);
            this.Name = "CoreDiagnostico";
            this.Text = "DiagnosticoYCotizacion";
            this.gbDiagnostico.ResumeLayout(false);
            this.gbDiagnostico.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCotizaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalleCotizacion)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtObs;
        private System.Windows.Forms.TextBox txtFallas;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Button btnRegistrarDiagnostico;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox gbDiagnostico;
        private System.Windows.Forms.ComboBox cboMecanico;
        private System.Windows.Forms.ComboBox cboVehiculo;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Button btnLimpiarDiagnostico;
        private System.Windows.Forms.TextBox txtCosto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cboDiagnostico;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cboItem;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Button btnQuitarItem;
        private System.Windows.Forms.Button btnAgregarItem;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.Button btnRegistrarCotizacion;
        private System.Windows.Forms.Button btnLimpiarCotizacion;
        private System.Windows.Forms.Label lblResumen;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cboFiltro;
        private System.Windows.Forms.Button btnAcepta;
        private System.Windows.Forms.Button btnRechaza;
        private System.Windows.Forms.DataGridView dgvCotizaciones;
        private System.Windows.Forms.DataGridView dgvDetalleCotizacion;
    }
}