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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            //Comando que sai da aplicação
            Application.Exit();
        }

        private void btnSenha_MouseDown(object sender, MouseEventArgs e)
        {
            //Evento chamado quando o ponteiro do mause clima em cima do elemento
            txtSenha.UseSystemPasswordChar = false; //Deixa o texto visivel
        }

        private void btnSenha_MouseUp(object sender, MouseEventArgs e)
        {
            //Evento chamado quando o ponteiro do mause clica de em cima do elemento
            txtSenha.UseSystemPasswordChar = true; //Deixa o texto com Password
        }
    }
}
