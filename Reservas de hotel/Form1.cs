using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Reservas_de_hotel
{
    public partial class Form1 : Form
    {
        private int contadorReservas = 0;
        private decimal acumuladorIngresos = 0m;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboTipo.Items.Clear();
            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");
            cboTipo.SelectedIndex = -1;

            lblResultado.Text = "Importe: RD$ 0.00  ITBIS: RD$ 0.00  Total: RD$ 0.00";
            lblAcumulado.Text = "Reservas: 0  Ingresos: RD$ 0.00";
        }

        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool esValido = true;

            // 1. txtHuesped: no vacío, sin números ni símbolos
            string huesped = txtHuesped.Text.Trim();
            if (string.IsNullOrWhiteSpace(huesped) || !Regex.IsMatch(huesped, @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$"))
            {
                errorProvider1.SetError(txtHuesped, "Debe ingresar un nombre válido (sin números ni símbolos).");
                esValido = false;
            }

            // 2. txtTelefono: 10 dígitos (se permiten guiones)
            string telefono = txtTelefono.Text.Trim();
            bool soloDigitosYGuiones = Regex.IsMatch(telefono, @"^[\d-]+$");
            string soloDigitos = telefono.Replace("-", "");

            if (!soloDigitosYGuiones || soloDigitos.Length != 10)
            {
                errorProvider1.SetError(txtTelefono, "El teléfono debe tener 10 dígitos (se permiten guiones).");
                esValido = false;
            }

            // 3. txtHabitacion: entero entre 101 y 120
            if (!int.TryParse(txtHabitacion.Text.Trim(), out int habitacion) || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                esValido = false;
            }

            // 4. cboTipo: opción seleccionada
            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Debe seleccionar un tipo de habitación.");
                esValido = false;
            }

            // 5. txtNoches: entero entre 1 y 30
            if (!int.TryParse(txtNoches.Text.Trim(), out int noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Las noches deben ser un entero entre 1 y 30.");
                esValido = false;
            }

            return esValido;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                MessageBox.Show(
                    "Hay campos inválidos.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            int habitacion = int.Parse(txtHabitacion.Text.Trim());
            string tipo = cboTipo.SelectedItem.ToString();
            int noches = int.Parse(txtNoches.Text.Trim());

            if (noches > 15)
            {
                DialogResult respGerencia = MessageBox.Show(
                    "Estadía de más de 15 noches, requiere confirmación de gerencia. ¿Desea continuar?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (respGerencia == DialogResult.No)
                {
                    return;
                }
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Desea confirmar la reserva?",
                "Confirmar reserva",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion == DialogResult.No)
            {
                return;
            }

            decimal tarifa = 0m;
            switch (tipo)
            {
                case "Sencilla":
                    tarifa = 2000m;
                    break;
                case "Doble":
                    tarifa = 3200m;
                    break;
                case "Suite":
                    tarifa = 5500m;
                    break;
            }

            decimal importe = tarifa * noches;
            if (noches >= 5)
            {
                importe = importe * 0.90m;
            }

            decimal itbis = importe * 0.18m;
            decimal total = importe + itbis;

            contadorReservas++;
            acumuladorIngresos += total;

            lblResultado.Text = $"Importe: RD$ {importe:N2}  ITBIS: RD$ {itbis:N2}  Total: RD$ {total:N2}";
            lblAcumulado.Text = $"Reservas: {contadorReservas}  Ingresos: RD$ {acumuladorIngresos:N2}";

            MessageBox.Show(
                $"Reserva registrada.\nHabitación: {habitacion}\nTotal: RD$ {total:N2}",
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            btnRegistrar.Enabled = false;
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            cboTipo.SelectedIndex = -1;
            txtNoches.Clear();
            lblResultado.Text = "Importe: RD$ 0.00  ITBIS: RD$ 0.00  Total: RD$ 0.00";
            errorProvider1.Clear();

            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (salir == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}