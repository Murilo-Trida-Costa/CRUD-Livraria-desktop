using System;
using System.Data;
using System.Data.SqlClient; //Biblioteca necessária para o uso do SQL | Exclusivo do SQL SERVER
using System.Windows.Forms;

namespace Livraria
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        //Váriavel do tipo estatica para armazenar o nome do atendente
        public static string usuario;
        public static int CodUsuario;

        //Estabelecendo conexão com banco de dados SQL Server

        //String que contem o caminho do servidor
        private static string caminhoDoServidor = @"Data Source = MURILOT; integrated security = SSPI; initial Catalog = BD_LIVRARIA";

        //Criando um objeto que realiza a conexão com BD
        SqlConnection cn = new SqlConnection(caminhoDoServidor);

        //objeto que permite colocar comando SQL de CRUD(slect, insert, update, delete)
        SqlCommand cmd = new SqlCommand();

        //Obejeto que irá recever os resultados do select (Sómente o select)
        //SqlDataReader data;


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

        private void button1_Click(object sender, EventArgs e)
        {
            //Verifica se as textBox estao preenchidas
            if (txtLogin.Text == "" || txtSenha.Text == "")
            {
                MessageBox.Show("Obrigatódior preenchar os campos Login e Senha!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                //Tenta executar 
                try
                {
                    //Abrindo a coneção com o banco de dados
                    cn.Open();

                    //Limpa os parametros que foram adicionado na consulta, caso já tenha sido executado
                    cmd.Parameters.Clear();

                    //Inserindo o comando SQL que será executado
                    cmd.CommandText = "Select * from Atendente where ds_Login = @login and ds_Senha = @senha and ds_status = 1";

                    //Adicioando os parametros ao cmd 
                    cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                    cmd.Parameters.AddWithValue("@senha", txtSenha.Text);

                    //Indicando em conexão e bando de dados o comando será executado
                    cmd.Connection = cn;

                    //Criando objeto data adpter para realizar as consultas
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    
                    //Craindo objeto data table para armazenar na memórias as tublas do BD
                    DataTable dataTable = new DataTable();

                    //Preenchendo o data table com as infromações obtidas com data adpter
                    dataAdapter.Fill(dataTable);

                    //Verifica se existe algum registro no banco de dados com os parametros passados
                    //Verifica a contagem de linhas 
                    if (dataTable.Rows.Count > 0)
                    {
                        //Pegando as dados da tabela salva na memória, na primeria linha no item ds_Login
                        usuario = dataTable.Rows[0]["ds_Login"].ToString();

                        //Pegando as dados da tabela salva na memória, na primeria linha no item ds_Login
                        CodUsuario = int.Parse(dataTable.Rows[0]["cd_Atendente"].ToString());

                        Menu menu = new Menu(); //Cria uma instancia da classe menu
                        this.Hide(); //Esconde o form de login
                        menu.ShowDialog(); //Faz a tela do menu aparecer
                        this.Close(); //Feche o from de login

                    }
                    else
                    {
                        MessageBox.Show("Digite os campos de campos Login e Senha CORRETEMENTE!!!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtLogin.Clear();
                        txtSenha.Clear();
                        txtLogin.Focus();
                    }
                }
                catch (Exception erro) //Caso haja algum erro e não possa ser executado
                {
                    MessageBox.Show(erro.Message);
                }
                finally //Independente se funcionou ou não, ele irá executar no final TRY-CATCH
                {
                    //Fecha a conexão com o banco de dados
                    cn.Close();
                }
            }

        }
    }
}
