namespace LaToscanaPedidos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.grpTamano = new System.Windows.Forms.GroupBox();
            this.rbPersonal = new System.Windows.Forms.RadioButton();
            this.rbMediana = new System.Windows.Forms.RadioButton();
            this.rbFamiliar = new System.Windows.Forms.RadioButton();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.chkQueso = new System.Windows.Forms.CheckBox();
            this.chkPepperoni = new System.Windows.Forms.CheckBox();
            this.chkVegetales = new System.Windows.Forms.CheckBox();
            this.grpEntrega = new System.Windows.Forms.GroupBox();
            this.rbLlevar = new System.Windows.Forms.RadioButton();
            this.rbDomicilio = new System.Windows.Forms.RadioButton();
            this.rbLocal = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblSubtotalTexto = new System.Windows.Forms.Label();
            this.lblDescuentoTexto = new System.Windows.Forms.Label();
            this.lblRecargoTexto = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.grpTamano.SuspendLayout();
            this.grpExtras.SuspendLayout();
            this.grpEntrega.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();

            // ===== pnlEncabezado =====
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(128, 24, 36);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(12, 12);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(640, 70);
            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(640, 32);
            this.lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // lblSubtitulo
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 40);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(640, 22);
            this.lblSubtitulo.Text = "Registro de pedidos";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ===== grpCliente =====
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblCantidad);
            this.grpCliente.Controls.Add(this.nudCantidad);
            this.grpCliente.Location = new System.Drawing.Point(12, 92);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(640, 95);
            this.grpCliente.TabIndex = 0;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del pedido";
            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(15, 30);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre completo:";
            // txtNombre
            this.txtNombre.Location = new System.Drawing.Point(140, 27);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(480, 23);
            this.txtNombre.TabIndex = 0;
            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 62);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Text = "Teléfono:";
            // txtTelefono
            this.txtTelefono.Location = new System.Drawing.Point(140, 59);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(200, 23);
            this.txtTelefono.TabIndex = 1;
            // lblCantidad
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(400, 62);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Text = "Cantidad:";
            // nudCantidad
            this.nudCantidad.Location = new System.Drawing.Point(480, 59);
            this.nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(80, 23);
            this.nudCantidad.TabIndex = 2;

            // ===== grpTamano =====
            this.grpTamano.Controls.Add(this.rbPersonal);
            this.grpTamano.Controls.Add(this.rbMediana);
            this.grpTamano.Controls.Add(this.rbFamiliar);
            this.grpTamano.Location = new System.Drawing.Point(12, 197);
            this.grpTamano.Name = "grpTamano";
            this.grpTamano.Size = new System.Drawing.Size(205, 120);
            this.grpTamano.TabIndex = 1;
            this.grpTamano.TabStop = false;
            this.grpTamano.Text = "Tamaño";
            // rbPersonal
            this.rbPersonal.AutoSize = true;
            this.rbPersonal.Location = new System.Drawing.Point(15, 28);
            this.rbPersonal.Name = "rbPersonal";
            this.rbPersonal.Text = "Personal";
            this.rbPersonal.CheckedChanged += new System.EventHandler(this.Tamano_CheckedChanged);
            // rbMediana
            this.rbMediana.AutoSize = true;
            this.rbMediana.Location = new System.Drawing.Point(15, 56);
            this.rbMediana.Name = "rbMediana";
            this.rbMediana.Text = "Mediana";
            this.rbMediana.CheckedChanged += new System.EventHandler(this.Tamano_CheckedChanged);
            // rbFamiliar
            this.rbFamiliar.AutoSize = true;
            this.rbFamiliar.Location = new System.Drawing.Point(15, 84);
            this.rbFamiliar.Name = "rbFamiliar";
            this.rbFamiliar.Text = "Familiar";
            this.rbFamiliar.CheckedChanged += new System.EventHandler(this.Tamano_CheckedChanged);

            // ===== grpExtras =====
            this.grpExtras.Controls.Add(this.chkQueso);
            this.grpExtras.Controls.Add(this.chkPepperoni);
            this.grpExtras.Controls.Add(this.chkVegetales);
            this.grpExtras.Enabled = false;
            this.grpExtras.Location = new System.Drawing.Point(229, 197);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new System.Drawing.Size(205, 120);
            this.grpExtras.TabIndex = 2;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extras";
            // chkQueso
            this.chkQueso.AutoSize = true;
            this.chkQueso.Location = new System.Drawing.Point(15, 28);
            this.chkQueso.Name = "chkQueso";
            this.chkQueso.Text = "Queso extra";
            // chkPepperoni
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Location = new System.Drawing.Point(15, 56);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Text = "Pepperoni";
            // chkVegetales
            this.chkVegetales.AutoSize = true;
            this.chkVegetales.Location = new System.Drawing.Point(15, 84);
            this.chkVegetales.Name = "chkVegetales";
            this.chkVegetales.Text = "Vegetales";

            // ===== grpEntrega =====
            this.grpEntrega.Controls.Add(this.rbLlevar);
            this.grpEntrega.Controls.Add(this.rbDomicilio);
            this.grpEntrega.Controls.Add(this.rbLocal);
            this.grpEntrega.Location = new System.Drawing.Point(447, 197);
            this.grpEntrega.Name = "grpEntrega";
            this.grpEntrega.Size = new System.Drawing.Size(205, 120);
            this.grpEntrega.TabIndex = 3;
            this.grpEntrega.TabStop = false;
            this.grpEntrega.Text = "Entrega";
            // rbLlevar
            this.rbLlevar.AutoSize = true;
            this.rbLlevar.Location = new System.Drawing.Point(15, 28);
            this.rbLlevar.Name = "rbLlevar";
            this.rbLlevar.Text = "Para llevar";
            // rbDomicilio
            this.rbDomicilio.AutoSize = true;
            this.rbDomicilio.Location = new System.Drawing.Point(15, 56);
            this.rbDomicilio.Name = "rbDomicilio";
            this.rbDomicilio.Text = "A domicilio";
            // rbLocal
            this.rbLocal.AutoSize = true;
            this.rbLocal.Location = new System.Drawing.Point(15, 84);
            this.rbLocal.Name = "rbLocal";
            this.rbLocal.Text = "En el local";

            // ===== pnlResumen =====
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(251, 236, 230);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblSubtotalTexto);
            this.pnlResumen.Controls.Add(this.lblDescuentoTexto);
            this.pnlResumen.Controls.Add(this.lblRecargoTexto);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Location = new System.Drawing.Point(12, 329);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(640, 120);
            this.pnlResumen.Visible = false;
            // lblSubtotalTexto
            this.lblSubtotalTexto.AutoSize = true;
            this.lblSubtotalTexto.Location = new System.Drawing.Point(20, 12);
            this.lblSubtotalTexto.Name = "lblSubtotalTexto";
            this.lblSubtotalTexto.Text = "Subtotal:";
            // lblDescuentoTexto
            this.lblDescuentoTexto.AutoSize = true;
            this.lblDescuentoTexto.Location = new System.Drawing.Point(20, 36);
            this.lblDescuentoTexto.Name = "lblDescuentoTexto";
            this.lblDescuentoTexto.Text = "Descuento:";
            // lblRecargoTexto
            this.lblRecargoTexto.AutoSize = true;
            this.lblRecargoTexto.Location = new System.Drawing.Point(20, 60);
            this.lblRecargoTexto.Name = "lblRecargoTexto";
            this.lblRecargoTexto.Text = "Recargo:";
            // lblSubtotal
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(140, 12);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Text = "RD$ 0.00";
            // lblDescuento
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(140, 36);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Text = "RD$ 0.00";
            // lblRecargo
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(140, 60);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Text = "RD$ 0.00";
            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(128, 24, 36);
            this.lblTotal.Location = new System.Drawing.Point(18, 82);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            // ===== pnlBotones =====
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(236, 226, 222);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Location = new System.Drawing.Point(12, 461);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(640, 56);
            this.pnlBotones.TabIndex = 4;
            // btnCalcular
            this.btnCalcular.Location = new System.Drawing.Point(80, 12);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(130, 32);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // btnLimpiar
            this.btnLimpiar.Location = new System.Drawing.Point(255, 12);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 32);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // btnSalir
            this.btnSalir.Location = new System.Drawing.Point(430, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(130, 32);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // ===== Form1 =====
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 529);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpTamano);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpEntrega);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlBotones);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "La Toscana - Pedidos";

            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.grpTamano.ResumeLayout(false);
            this.grpTamano.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            this.grpEntrega.ResumeLayout(false);
            this.grpEntrega.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.GroupBox grpTamano;
        private System.Windows.Forms.RadioButton rbPersonal;
        private System.Windows.Forms.RadioButton rbMediana;
        private System.Windows.Forms.RadioButton rbFamiliar;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.CheckBox chkQueso;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkVegetales;
        private System.Windows.Forms.GroupBox grpEntrega;
        private System.Windows.Forms.RadioButton rbLlevar;
        private System.Windows.Forms.RadioButton rbDomicilio;
        private System.Windows.Forms.RadioButton rbLocal;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblSubtotalTexto;
        private System.Windows.Forms.Label lblDescuentoTexto;
        private System.Windows.Forms.Label lblRecargoTexto;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}