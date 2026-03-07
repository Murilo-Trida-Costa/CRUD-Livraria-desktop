using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //Biblioteca necessaria para realizar consultas SQL

namespace Livraria
{
    public partial class Cliente : UserControl
    {
        //Estabelecendo conexão com banco de dados SQL Server

        //String que contem o caminho do servidor
        private static string caminhoDoServidor = @"Data Source = MURILOT; integrated security = SSPI; initial Catalog = BD_LIVRARIA";

        //Criando um objeto que realiza a conexão com BD
        SqlConnection cn = new SqlConnection(caminhoDoServidor);

        //objeto que permite colocar comando SQL de CRUD(slect, insert, update, delete)
        SqlCommand cmd = new SqlCommand(); //Pode ser declarado aqui ou mais abaixo
        public Cliente()
        {
            InitializeComponent();
        }
        //Desabilita os campos
        private void desabilitaCampos()
        {
            btnNovo.Enabled = true;
            txtNome.Enabled = false;
            txtEmail.Enabled = false;
            txtTefone.Enabled = false;
            txtLogradouro.Enabled = false;
            txtNumero.Enabled = false;
            txtComplemento.Enabled = false;
            txtBairo.Enabled = false;
            txtCidade.Enabled = false;
            txtCPF.Enabled = false;
            cbbUF.Enabled = false;
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnCancelar.Enabled = false;
            label2.Visible = false;
            lbCodigo.Visible = false;
            labelCNPJ.Visible = false;
            txtCNPJ.Visible = false;
            cbbPessoa.Enabled = false;
            txtCEP.Enabled = false;
        }

        //Método que abilita os campos
        private void habilitaCampos()
        {
            txtNome.Enabled = true;
            btnSalvar.Enabled = true;
            txtEmail.Enabled = true;
            txtTefone.Enabled = true;
            txtLogradouro.Enabled = true;
            txtNumero.Enabled = true;
            txtComplemento.Enabled = true;
            txtBairo.Enabled = true;
            txtCidade.Enabled = true;
            txtCPF.Enabled = true;
            cbbUF.Enabled = true;
            btnAlterar.Enabled = true;
            btnCancelar.Enabled = true;
            btnNovo.Enabled = false;
            txtNome.Focus();
            txtPesquisaCliente.Text = "";
            labelCNPJ.Visible = true;
            txtCNPJ.Visible = true;
            cbbPessoa.Enabled = true;
            txtCEP.Enabled = true;
        }

        //Método que limpa os campos
        private void Limpar()
        {
            txtNome.Clear();
            dgvCliente.DataSource = null;
            lbCodigo.Visible = false;
            label2.Visible = false;
            txtNome.Clear();
            txtEmail.Clear();
            txtTefone.Clear();
            txtLogradouro.Clear();
            txtNumero.Clear();
            txtComplemento.Clear();
            txtBairo.Clear();
            txtCidade.Clear();
            txtCPF.Clear();
            txtCEP.Clear();
            txtCNPJ.Clear();
            cbbUF.SelectedIndex = -1;
            cbbPessoa.SelectedIndex = -1;
            txtPesquisaCliente.Text = "";
            labelCNPJ.Visible = true;
            txtCNPJ.Visible = true;
            dgvCliente.DataSource= null;
        }
        private void manipularDados()
        {
           
        }

        private void cbbPessoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Se houber nada marcado
            if(cbbPessoa.SelectedIndex == -1)
            {
                labelCNPJ.Visible = false;
                txtCNPJ.Visible = false;

            }else if (cbbPessoa.SelectedIndex == -0) //Se estivar selecionando pessoa fisica
            {
                labelCNPJ.Visible = false;
                txtCNPJ.Visible = false;
            }
            else
            {
                labelCNPJ.Visible = true;
                txtCNPJ.Visible = true;
            }
        }

        private void Cliente_Load(object sender, EventArgs e)
        {
            //Chamada da função que desabilita os campos
            desabilitaCampos(); 
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            //Chamada da função habilita campos
            habilitaCampos();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //Chamda da função limpar campos
            Limpar();

            //Chamada da fumção que desabilita os campos
            desabilitaCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            //Validações do cliente
            if (rbInativo.Checked)
            {
                MessageBox.Show("Para inserir um cliente você precisa marcar o botão ativo", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);

                //Deixa o cliente selecionado
                rbAtivo.Checked = true;
            }else if (txtNome.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo nome", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtEmail.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo E-mail", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtTefone.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo Telefone", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtTefone.Text.Length < 11)
            {
                MessageBox.Show("Obrigatorio informar um telefone valido", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (cbbPessoa.SelectedIndex == -1)
            {
                MessageBox.Show("Obrigatorio informar o tipo de pessoa", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (cbbPessoa.SelectedIndex == 0 && txtCPF.Text.Length < 11)
            {
                MessageBox.Show("Obrigatorio informar um CPF valido", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (cbbPessoa.SelectedIndex == 1 && txtCNPJ.Text.Length < 14)
            {
                MessageBox.Show("Obrigatorio informar um CNPJ valido", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtLogradouro.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo Logradouro", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtNumero.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo Número", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtBairo.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo Bairro", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtCidade.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo Cidade", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtCEP.Text == "")
            {
                MessageBox.Show("Obrigatorio preenchar o campo CEP", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (txtCEP.Text.Length < 8)
            {
                MessageBox.Show("Obrigatorio preenchar o campo CEP", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else if (cbbUF.SelectedIndex == -1)
            {
                MessageBox.Show("Obrigatorio infromar o estado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Question);
            }
            else
            {
                try
                {
                    //Pegando os valores do form
                    string nome = txtNome.Text;
                    string email = txtEmail.Text;
                    string CPF = "";
                    string CNPJ = "";
                    string logradouro = txtLogradouro.Text;
                    string complemento = txtComplemento.Text;
                    string numero = txtNumero.Text;
                    string bairro = txtBairo.Text;
                    string cidade = txtCidade.Text;
                    string CEP = txtCEP.Text;
                    string UF = cbbUF.Text;
                    string telefone = txtTefone.Text;
                    string pessoa = "";

                    //Vericando qual das das pessas foram clicadas
                    if (cbbPessoa.SelectedIndex == 0)
                    {
                        pessoa = "F";
                        CPF = txtCPF.Text;
                        CNPJ = "";
                    }
                    else
                    {
                        pessoa = "J";
                        CPF = "";
                        CNPJ = txtCNPJ.Text;
                    }

                    //String amarzenando o string de consulta
                    string insertSQL = "insert into Cliente (nm_cliente, ds_Email, no_CPF, no_CNPJ, nm_Logradouro, no_Logradouro, ds_Complemento, nm_Bairo, nm_Cidade, sg_UF, no_CEP, ds_status, ds_pessoa) " +
                        "values (@nome, @email, @cpf, @cnpj, @logradouro, @numero, @complemento, @bairro, @Cidade, @uf, @cep, 1, @pessoa)" +
                        "SELECT SCOPE_IDENTITY()"; //Comando SQL que reronar qual foi o PK do item cada 

                    //Abrindo a coneção
                    cn.Open();

                    //Adicionando o local da conexão para a consulta
                    cmd.Connection = cn;

                    //Adicionando o comando SQL
                    cmd.CommandText = insertSQL;

                    //Limpando os parametros do cmd
                    cmd.Parameters.Clear();

                    //Inserindo os parametros
                    cmd.Parameters.AddWithValue("@nome", nome);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@cpf", CPF);
                    cmd.Parameters.AddWithValue("@cnpj", CNPJ);
                    cmd.Parameters.AddWithValue("@logradouro", logradouro);
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@complemento", complemento);
                    cmd.Parameters.AddWithValue("@bairro", bairro);
                    cmd.Parameters.AddWithValue("@Cidade", cidade);
                    cmd.Parameters.AddWithValue("@uf", UF);
                    cmd.Parameters.AddWithValue("@cep", CEP);
                    cmd.Parameters.AddWithValue("@pessoa", pessoa);

                    ////Executando o comando | e várivel que armazena o novo telefone
                    int cb = Convert.ToInt32(cmd.ExecuteScalar());

                    //Obtem o PK do cliente | @cb se torna um parametro com o valor
                    //cmd.Parameters.AddWithValue("@cb", 0).Direction = ParameterDirection.Output;

                    //Executando o comando
                    //cmd.ExecuteNonQuery();


                    //INSERT NA TABELA TELEFONE

                    //Variavel que contem o outro insert
                    string inserTelefoneSQL = "insert into Telefone(no_Telefone, cd_Cliente) values (@telefone, @PKcliente)";

                    //Adicionando o local da conexão para a consulta
                    cmd.Connection = cn;

                    //Adicionando o comando SQL
                    cmd.CommandText = inserTelefoneSQL;

                    //Limpando os parametros do cmd
                    cmd.Parameters.Clear();

                    //Inserindo os parametros
                    cmd.Parameters.AddWithValue("@PKcliente", cb);
                    cmd.Parameters.AddWithValue("@telefone", telefone);

                    //Executando o comando
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("OS dados do cliente foram inseridos com sucesso", "Inserção de dados");
                    Limpar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    cn.Close();
                }
                
            }
        }

        private void txtPesquisaCliente_TextChanged(object sender, EventArgs e)
        {
            //
            if(txtPesquisaCliente.Text != "")
            {
                try
                {
                    //Abrindo a coneção
                    cn.Open();

                    //Adicionando o local da conexão para a consulta
                    cmd.Connection = cn;

                    //String contendo a View
                    string view = "select * from ConsultaCliente where Nome like @cliente";

                    //Adicionando o comando SQL
                    cmd.CommandText = view;

                    //Limpando os parametros do cmd
                    cmd.Parameters.Clear();

                    //Inserindo os parametros
                    cmd.Parameters.AddWithValue("@cliente", "%" + txtPesquisaCliente.Text + "%");

                    //Recebe os dados de uma tabela após a execução de um select
                    SqlDataAdapter dataAdapter = new SqlDataAdapter();

                    //Representa uma ou mais tabelas de dados, as quais permacem alocadas na memória
                    DataTable datatable = new DataTable();

                    //Recebendo os dados da instrução select
                    dataAdapter.SelectCommand = cmd;

                    //Preenchendo o datatable com as informações obtidas no dataAdpter
                    dataAdapter.Fill(datatable);

                    //Daregando o dgv com o datatable
                    dgvCliente.DataSource = datatable;
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void dgvCliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}