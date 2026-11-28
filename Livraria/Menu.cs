using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Livraria
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void atendente1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            this.Hide();
            login.ShowDialog();
            this.Close();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            lbUsuarioLogado.Text = Login.usuario;

        }

        private void btnFuncionario_Click(object sender, EventArgs e)
        {
            atendente1.BringToFront();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            cliente1.BringToFront();
        }

        private void cliente1_Load(object sender, EventArgs e)
        {

        }
    }
}
