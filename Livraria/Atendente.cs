using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.Data.SqlClient; //Biblioteca necessario para se conectar com o banco de dados

namespace Livraria
{
    public partial class Atendente : UserControl
    {
        //Estabelecendo conexão com banco de dados SQL Server

        //String que contem o caminho do servidor
        private static string caminhoDoServidor = @"Data Source = MURILOT; integrated security = SSPI; initial Catalog = BD_LIVRARIA";

        //Criando um objeto que realiza a conexão com BD
        SqlConnection cn = new SqlConnection(caminhoDoServidor);

        //objeto que permite colocar comando SQL de CRUD(slect, insert, update, delete)
        SqlCommand cmd = new SqlCommand(); //Pode ser declarado aqui ou mais abaixo

        //Obejeto que irá recever os resultados do select (Sómente o select)
        SqlDataReader data;

        public Atendente()
        {
            InitializeComponent();
        }

        //Evento carregado quando o fumulario carraga
        private void Atendente_Load(object sender, EventArgs e)
        {
            desabilitaCampos(); 
        }

        //Desabilita os campos
        private void desabilitaCampos()
        {
            btnNovo.Enabled = true;
            txtNome.Enabled = false;
            txtLogin.Enabled = false;
            txtSenha.Enabled = false;
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnCancelar.Enabled = false;
            label2.Visible = false;
            lbCodigo.Visible = false;
        }

        //Método que abilita os campos
        private void habilitaCampos()
        {
            txtNome.Enabled = true;
            txtLogin.Enabled = true;
            txtSenha.Enabled = true;
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNovo.Enabled = false;
            txtNome.Focus();
            txtPesquisaFunc.Text = "";
            dgvFucn.DataSource = null;
        }

        private void Limpar()
        {
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            rdMasc.Checked = true;
            dgvFucn.DataSource = null;
            lbCodigo.Visible = false;
            label2.Visible = false;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            habilitaCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            desabilitaCampos();
            Limpar();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            //Verifica se os campos foram preenchidos
            if(txtNome.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo nome", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();

            }else if(txtLogin.Text == ""){

                MessageBox.Show("Obrigatorio informar o campo Login", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLogin.Focus();

            }else if(txtSenha.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo Senha", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Focus();

            }else if (txtSenha.TextLength < 8)
            {
                MessageBox.Show("O campo senha deve conter no minimo 8 Caractes", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (rbInativo.Checked)
            {
                MessageBox.Show("Imposivel cadastal algem com o status inativo", "Erro ao tentar Gravar", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                //Pegando varávies do form
                string nome = txtNome.Text;
                string login = txtLogin.Text;
                string senha = txtSenha.Text;

                //String contendo o comando SQL para inserir os dados
                string ComandoSQL = "insert into Atendente (ds_Login, ds_Senha, nm_Atendente, ds_status) values (@login, @senha, @nome, 1)";

                try
                {
                    //Abrindo conexão com BD
                    cn.Open();

                    //Carraga o comando SQL para o cmd
                    cmd.CommandText = ComandoSQL;

                    //Carregando o comando no conexão
                    cmd.Connection = cn;

                    //Adicionando parametros para a String contendo o comando SQL
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);
                    cmd.Parameters.AddWithValue("@nome", nome);

                    //Executa o comando SQL para (insert), que realiza significa executar sem consulta
                    cmd.ExecuteNonQuery();

                    //Limpa os campos
                    Limpar();

                    MessageBox.Show("Atendente cadastrado com suceso!", "Sucesso!!!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    //Fechando a minha conexão
                    cn.Close();
                }

            }
        }

        //Evento chamado toda vez que uma altereção na TextBox é detectada
        private void txtPesquisaFunc_TextChanged(object sender, EventArgs e)
        {
            //Verifica se o campo está preenchido
            if(txtPesquisaFunc.Text != "")
            {
                try
                {
                    //Abrindo a coneção com o BD
                    cn.Open();

                    //Inserindo o comando SQL de busca (Nesse caso diretamente no CommandText)
                    cmd.CommandText = "select cd_Atendente as [Código de identifição], ds_Login as [Login], ds_Senha as [Senha], nm_Atendente as [Nome do Adendente], ds_status as [Status de Atividade] from Atendente where nm_Atendente like @busca";

                    //Carregando o comando no conexão
                    cmd.Connection = cn;

                    //Limpa os parametros que foram adicionado na consulta, caso já tenha sido executado
                    cmd.Parameters.Clear();

                    //Adicionando os paremetros
                    cmd.Parameters.AddWithValue("@busca", "%" + txtPesquisaFunc.Text + "%");

                    //Recebe os dados de uma tabela após a execução de um select
                    SqlDataAdapter dataAdapter = new SqlDataAdapter();

                    //Representa uma ou mais tabelas de dados, as quais permacem alocadas na memória
                    DataTable datatable = new DataTable();

                    //Recebendo os dados da instrução select
                    dataAdapter.SelectCommand = cmd;

                    //Preenchendo o datatable com as informações obtidas no dataAdpter
                    dataAdapter.Fill(datatable);

                    //Daregando o dgv com o datatable
                    dgvFucn.DataSource = datatable;

                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.ToString());

                }finally {
                    cn.Close(); 
                }
            }
            else
            {
                //Caso esteja vazio o txtBox ele irá apagar todos os dados
                dgvFucn.DataSource = null;
            }
        }

        //Evento chamado quando se clica dias vezes em um elemento
        private void dgvFucn_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            CarregaCampos();

            //
            if (rdMasc.Checked)
            {
                btnExcluir.Enabled = true;
            }
            else
            {
                btnExcluir.Enabled = false;
            }
        }

        //Método que carrega os campos com as informãções do DGV 
        private void CarregaCampos()
        {
            //Pegando as informações do dgv e atruibuindo os campos
            //dgvFucn.SelectedRows[número da linha].Cells[número da celula].Value.ToString();
            lbCodigo.Text = dgvFucn.SelectedRows[0].Cells[0].Value.ToString();
            txtLogin.Text = dgvFucn.SelectedRows[0].Cells[1].Value.ToString();
            txtSenha.Text = dgvFucn.SelectedRows[0].Cells[2].Value.ToString();
            txtNome.Text = dgvFucn.SelectedRows[0].Cells[3].Value.ToString();

            //Pegando o valor da primeria linha selecionada e também da quinta coluna
            bool status = Boolean.Parse(dgvFucn.SelectedRows[0].Cells[4].Value.ToString());

            //Verifica e direcionoa das opções está ativa
            if (status == true)
            {
                rdMasc.Checked = true;
            }
            else
            {
                rbInativo.Checked = true;
            }

             //Chamada da função manipular dados
             manipularDados();
        }

        private void manipularDados()
        {
            btnAlterar.Enabled = true;
            btnCancelar.Enabled = true;
            btnExcluir.Enabled= true;
            btnNovo.Enabled = false;
            btnSalvar.Enabled = false;
            txtNome.Enabled = true;
            txtLogin.Enabled = true;
            txtSenha.Enabled = true;
            lbCodigo.Visible = true;
            label2.Visible = true;
            dgvFucn.DataSource = null;
            txtPesquisaFunc.Text = "";
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            //Verifica se os campos foram preenchidos
            if (txtNome.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo nome", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();

            }
            else if (txtLogin.Text == "")
            {

                MessageBox.Show("Obrigatorio informar o campo Login", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLogin.Focus();

            }
            else if (txtSenha.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo Senha", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Focus();

            }
            else if (txtSenha.TextLength < 8)
            {
                MessageBox.Show("O campo senha deve conter no minimo 8 Caractes", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else if (rbInativo.Checked)
            {
                MessageBox.Show("Para inativar o funcionário é preciso cilicar no botão remover", "Erro na operação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Pegando varávies do form
                string nome = txtNome.Text;
                string login = txtLogin.Text;
                string senha = txtSenha.Text;
                int id = int.Parse(lbCodigo.Text);
              

                 //String contendo o comando SQL para inserir os dados
                 string ComandoSQL = "update Atendente set ds_Login = @login, ds_Senha = @senha, nm_Atendente = @nome, ds_status = 1 where cd_Atendente = @id";

                try
                {
                    //Abrindo conexão com BD
                    cn.Open();

                    //Carraga o comando SQL para o cmd
                    cmd.CommandText = ComandoSQL;

                    //Carregando o comando no conexão
                    cmd.Connection = cn;

                    //Adicionando parametros para a String contendo o comando SQL
                    cmd.Parameters.AddWithValue("@login", login);
                    cmd.Parameters.AddWithValue("@senha", senha);
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@id", id);

                    //Executa o comando SQL para (insert), que realiza significa executar sem consulta
                    cmd.ExecuteNonQuery();

                    //Limpa os campos
                    Limpar();

                    MessageBox.Show("Atendente alterado com suceso!", "Sucesso!!!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    //Fechando a minha conexão
                    cn.Close();
                }
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            //Verifica se os campos foram preenchidos
            if (txtNome.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo nome", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNome.Focus();

            }
            else if (txtLogin.Text == "")
            {

                MessageBox.Show("Obrigatorio informar o campo Login", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtLogin.Focus();

            }
            else if (txtSenha.Text == "")
            {
                MessageBox.Show("Obrigatorio informar o campo Senha", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSenha.Focus();

            }
            else if (txtSenha.TextLength < 8)
            {
                MessageBox.Show("O campo senha deve conter no minimo 8 Caractes", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }else if (rdMasc.Checked)
            {
                MessageBox.Show("Para remover o resigistro você precisa inativar o funcionario", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                //Armazena o resultada da opção digitada pelo usuário na MessageBox
                DialogResult dialogResult = MessageBox.Show("Você tem certeza que deseja remover esse registro", "Exclução de Registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                //Verifica o resultado da caixa de dialogo
                if (dialogResult == DialogResult.OK)
                {
                    //Para a execução do código
                    return;
                }
                else
                {
                    try
                    {
                        //Abrindo coneção com o banco de dados
                        cn.Open();

                        //String contendo o comando SQL
                        string comandoSQL = "update Atendente set ds_status = 0 where cd_atendente = @id";

                        //Definicndo o comando sql que será executado
                        cmd.CommandText = comandoSQL;

                        //Definindo em qual BD o comando vai ser realizado
                        cmd.Connection = cn;

                        //Limpando os parametros (Das consultas anteriores)
                        cmd.Parameters.Clear();

                        //Adicionado os parametros
                        int id = int.Parse(lbCodigo.Text);
                        cmd.Parameters.AddWithValue("id", id);

                        //Executando o comando SQL
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Exclusão foi executada com sucesso!", "Exclusão");

                        //Chamada do método Limpar
                        Limpar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        //Fechando a conexão com o servidor
                        cn.Close();
                    }
                }
            }
        }
    }
}
