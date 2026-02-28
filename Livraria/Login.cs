using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //Biblioteca necessária para o uso do SQL | Exclusivo do SQL SERVER

namespace Livraria
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        //Estabelecendo conexão com banco de dados SQL Server

        //String que contem o caminho do servidor
        private static string caminhoDoServidor = @"Data Source = MURILOT; integrated security = SSPI; Catalog = BD_LIVRARIA";

        //Criando um objeto que realiza a conexão com BD
        SqlConnection cn = new SqlConnection(caminhoDoServidor);

        //objeto que permite colocar comando SQL de CRUD(slect, insert, update, delete)
        SqlCommand cmd = new SqlCommand();

        //Obejeto que irá recever os resultados do select (Sómente o select)
        SqlDataReader data;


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
