using System;
using System.Globalization;
using System.Windows.Forms;

namespace LaToscanaPedidos
{
    public partial class Form1 : Form
    {
        // Precios de tamaño
        private const decimal PRECIO_PERSONAL = 250m;
        private const decimal PRECIO_MEDIANA = 450m;
        private const decimal PRECIO_FAMILIAR = 700m;

        // Ingredientes extra (por pizza)
        private const decimal PRECIO_QUESO = 80m;
        private const decimal PRECIO_PEPPERONI = 100m;
        private const decimal PRECIO_VEGETALES = 60m;

        // Entrega
        private const decimal PORC_DESCUENTO_LLEVAR = 0.05m;
        private const decimal RECARGO_DOMICILIO = 150m;

        public Form1()
        {
            InitializeComponent();
        }

        // Habilita grpExtras solo cuando hay un tamaño elegido
        private void Tamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // ----- Validaciones -----
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe escribir el nombre del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Debe escribir el teléfono del cliente.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar el tamaño de la pizza.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de entrega.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ----- Proceso -----
            decimal precioTamano = 0;
            if (rbPersonal.Checked) precioTamano = PRECIO_PERSONAL;
            else if (rbMediana.Checked) precioTamano = PRECIO_MEDIANA;
            else if (rbFamiliar.Checked) precioTamano = PRECIO_FAMILIAR;

            decimal extras = 0;
            if (chkQueso.Checked) extras += PRECIO_QUESO;
            if (chkPepperoni.Checked) extras += PRECIO_PEPPERONI;
            if (chkVegetales.Checked) extras += PRECIO_VEGETALES;

            int cantidad = (int)nudCantidad.Value;

            decimal subtotal = (precioTamano + extras) * cantidad;
            decimal descuento = rbLlevar.Checked ? subtotal * PORC_DESCUENTO_LLEVAR : 0;
            decimal recargo = rbDomicilio.Checked ? RECARGO_DOMICILIO : 0;
            decimal total = subtotal - descuento + recargo;

            // ----- Salida -----
            lblSubtotal.Text = FormatoRD(subtotal);
            lblDescuento.Text = FormatoRD(descuento);
            lblRecargo.Text = FormatoRD(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + FormatoRD(total);

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            
            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            lblSubtotal.Text = FormatoRD(0);
            lblDescuento.Text = FormatoRD(0);
            lblRecargo.Text = FormatoRD(0);
            lblTotal.Text = "TOTAL A PAGAR: " + FormatoRD(0);

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
        
        // Formato: RD$ 1,260.00
        private string FormatoRD(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}

