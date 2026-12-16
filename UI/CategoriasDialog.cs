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

namespace SistemaVotacao.UI
{
    public partial class CategoriasDialog : BaseDialog
    {
        private const int COLUMN_ID = 0;
        private const int COLUMN_NOME = 1;
        private const int COLUMN_DESCRICAO = 2;
        private const int COLUMN_CANDIDATOS = 3;
        private const int COLUMN_EXCLUIR = 4;
        private const int COLUMN_COUNT = 5;

        public CategoriasDialog()
        {
            InitializeComponent();
        }

        private void DataShow()
        {
            dataGridView1.Rows.Clear();

            var lista = Categoria.Listar(Connection);
            foreach (var item in lista)
            {
                object[] row = new object[COLUMN_COUNT];
                row[COLUMN_ID] = item.ID;
                row[COLUMN_NOME] = item.Nome;
                row[COLUMN_DESCRICAO] = item.Descricao;
                row[COLUMN_CANDIDATOS] = "Acessar";
                row[COLUMN_EXCLUIR] = "Excluir";
                int index = dataGridView1.Rows.Add(row);
                dataGridView1.Rows[index].Height = 34;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void CategoriasDialog_Load(object sender, EventArgs e)
        {
            DataShow();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CdastroCategoria dialog = new CdastroCategoria();
            if (dialog.ShowDialog(this) == DialogResult.Yes)
                this.DataShow();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.DataShow();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;


            string id = dataGridView1.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString();
            Categoria cat = new Categoria();

            if (e.ColumnIndex == COLUMN_EXCLUIR)
            {
                if (cat.Load(Connection, int.Parse(id)))
                {
                    if (MessageBox.Show("Tem certeza que deseja excluir este registro?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        if (cat.Delete(Connection))
                        {
                            CategoriaCandidato.DeleteCandidatos(Connection, id);
                            MessageBox.Show("Deletado com sucesso");
                            DataShow();
                        }
                    }
                }
            }
            else if (e.ColumnIndex == COLUMN_CANDIDATOS)
            {
                if (cat.Load(Connection, int.Parse(id)))
                {
                    CategoriaCandidatosDialog dialog = new CategoriaCandidatosDialog(cat);
                    dialog.ShowDialog(this);
                }
            }
        }
    }
}
