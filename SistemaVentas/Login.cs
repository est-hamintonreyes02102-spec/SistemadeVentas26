using CapaDatos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVentas
{
    public partial class Login : Form
    {
        

        public Login()
        {
            InitializeComponent();
            InitializeCustomCloseButton();
            this.label3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.label3_MouseDown);
            this.label3.MouseMove += new System.Windows.Forms.MouseEventHandler(this.label3_MouseMove);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            int IdUsuario = CD_Usuario.LoginUsuario(txtUsuario.Text,txtClave.Text);
            if(IdUsuario != 0)
            {
                MDIMaster frm = new MDIMaster(IdUsuario);
                frm.Show();
                this.Hide();
                frm.FormClosing += Frm_Closing;
            }
            else{
                MessageBox.Show(Properties.Resources.Login_InvalidCredentials_Message, Properties.Resources.Login_InvalidCredentials_Title, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            
        }
        private void Frm_Closing(object sender, FormClosingEventArgs e)
        {
            txtUsuario.Text = "";
            txtClave.Text = "";
            txtUsuario.Focus();
            this.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        // Permitir arrastrar el formulario
        private Point lastPoint;
        private void label3_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void label3_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        // Botón de cerrar personalizado
        private void InitializeCustomCloseButton()
        {
            Button closeButton = new Button();
            closeButton.Text = "X";
            closeButton.ForeColor = Color.White;
            closeButton.BackColor = Color.FromArgb(45, 45, 48);
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Size = new Size(30, 30);
            closeButton.Location = new Point(this.Width - closeButton.Width - 5, 5);
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.Click += (s, e) => { this.Close(); };
            this.Controls.Add(closeButton);
            closeButton.BringToFront();
        }
    }
}
