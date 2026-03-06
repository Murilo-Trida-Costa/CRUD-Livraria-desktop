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
    }
}