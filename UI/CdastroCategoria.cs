using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using SistemaVotacao.MODELS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaVotacao.UI
{
    public partial class CdastroCategoria : BaseDialog
    {
        public CdastroCategoria()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (uxNome.Text.Trim().Length == 0 || uxDescricao.Text.Trim().Length == 0)
            {
                MessageBox.Show("Preencha nome e descrição");
                return;
            }

            Categoria c = new Categoria() { ID = -1, Nome = uxNome.Text, Descricao = uxDescricao.Text };
            if (c.Save(Connection))
            {
                MessageBox.Show("Cadastrado com sucesso!");
                this.DialogResult = DialogResult.Yes;
                this.Close();
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
