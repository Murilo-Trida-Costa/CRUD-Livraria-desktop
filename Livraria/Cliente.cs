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
    public partial class Cliente : UserControl
    {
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

            }
        }
    }
}