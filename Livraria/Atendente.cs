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

namespace Livraria
{
    public partial class Atendente : UserControl
    {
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
        }

        private void Limpar()
        {
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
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
    }
}
