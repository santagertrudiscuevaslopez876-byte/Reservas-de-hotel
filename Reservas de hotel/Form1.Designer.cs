using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Reservas_de_hotel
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            txtHuesped = new TextBox();
            label2 = new Label();
            txtHabitacion = new TextBox();
            label3 = new Label();
            label4 = new Label();
            txtTelefono = new TextBox();
            label5 = new Label();
            txtNoches = new TextBox();
            lblResultado = new Label();
            lblAcumulado = new Label();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            cboTipo = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 67);
            label1.Name = "label1";
            label1.Size = new Size(87, 25);
            label1.TabIndex = 0;
            label1.Text = "Huesped:";
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(157, 64);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(276, 31);
            txtHuesped.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 138);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 2;
            label2.Text = "Habitacion:";
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(176, 138);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(126, 31);
            txtHabitacion.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(353, 144);
            label3.Name = "label3";
            label3.Size = new Size(51, 25);
            label3.TabIndex = 4;
            label3.Text = "Tipo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(537, 60);
            label4.Name = "label4";
            label4.Size = new Size(83, 25);
            label4.TabIndex = 6;
            label4.Text = "Telefono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(626, 57);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(142, 31);
            txtTelefono.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(648, 150);
            label5.Name = "label5";
            label5.Size = new Size(75, 25);
            label5.TabIndex = 8;
            label5.Text = "Noches:";
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(751, 150);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(123, 31);
            txtNoches.TabIndex = 9;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(46, 294);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(525, 25);
            lblResultado.TabIndex = 10;
            lblResultado.Text = "Importe: RD$ 0.00  ITBIS: RD$ 0.00  Total: RD$ 0.00";
            // 
            // lblAcumulado
            // 
            lblAcumulado.AutoSize = true;
            lblAcumulado.Location = new Point(43, 386);
            lblAcumulado.Name = "lblAcumulado";
            lblAcumulado.Size = new Size(298, 25);
            lblAcumulado.TabIndex = 11;
            lblAcumulado.Text = "Reservas: 0  Ingresos: RD$ 0.00";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(35, 486);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(163, 52);
            btnRegistrar.TabIndex = 12;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Location = new Point(253, 486);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(180, 52);
            btnNuevaReserva.TabIndex = 13;
            btnNuevaReserva.Text = "Nueva reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(596, 486);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(194, 64);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(432, 144);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(170, 33);
            cboTipo.TabIndex = 15;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 587);
            Controls.Add(cboTipo);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(lblAcumulado);
            Controls.Add(lblResultado);
            Controls.Add(txtNoches);
            Controls.Add(label5);
            Controls.Add(txtTelefono);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtHabitacion);
            Controls.Add(label2);
            Controls.Add(txtHuesped);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Hotel Brisas del Este - Reservas (frmReservas)";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtHuesped;
        private Label label2;
        private TextBox txtHabitacion;
        private Label label3;
        private Label label4;
        private TextBox txtTelefono;
        private Label label5;
        private TextBox txtNoches;
        private Label lblResultado;
        private Label lblAcumulado;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;
        private ComboBox cboTipo;
        private ErrorProvider errorProvider1;
    }
}