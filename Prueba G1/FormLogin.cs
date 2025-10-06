using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prueba_G1
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.Load += FormLogin_Load;
            comboBoxUsuarios.SelectedIndexChanged += comboBoxUsuarios_SelectedIndexChanged;
            buttonLogin.Click += buttonLogin_Click;
            pictureBox1.BorderStyle = BorderStyle.None;

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            comboBoxUsuarios.Items.Clear();
            comboBoxUsuarios.Items.Add("admin");
            comboBoxUsuarios.Items.Add("Vendedor1");
            comboBoxUsuarios.Items.Add("Vendedor2");
            comboBoxUsuarios.SelectedIndex = 0; // Selecciona el primero por defecto
        }
        private void comboBoxUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esAdmin = comboBoxUsuarios.SelectedItem.ToString() == "admin";
            textBoxPassword.Visible = esAdmin;
            labelPassword.Visible = esAdmin;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string usuario = comboBoxUsuarios.SelectedItem.ToString();
            if (usuario == "admin")
            {
                if (textBoxPassword.Text == "1234") // Cambia la contraseña si lo deseas
                {
                    // Inicio de sesión exitoso
                    this.Hide();
                    using (Vendendor1 form2 = new Vendendor1())
                    {
                        form2.ShowDialog();
                    }
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.");
                }
            }
            else
            {
                // Inicio de sesión exitoso para otros usuarios
                this.Hide();
                using (Form2 form2 = new Form2())
                {
                    form2.ShowDialog();
                }
                this.Show();
            }
        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxUsuarios_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
