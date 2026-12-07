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
        private const int COLUMN_EXCLUIR = 3;
        private const int COLUMN_CANDIDATOS = 4;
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
                row[COLUMN_EXCLUIR] = "Excluir";
                row[COLUMN_CANDIDATOS] = "Editar";
                int index = dataGridView1.Rows.Add(row);
                dataGridView1.Rows[index].Height = 34;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            if (e.ColumnIndex == COLUMN_EXCLUIR)
            {
                string id = dataGridView1.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString();
                Categoria cat = new Categoria();
                if (cat.Load(Connection, int.Parse(id)))
                {
                    if (cat.Delete(Connection))
                    {
                        CategoriaCandidato.DeleteCandidatos(Connection, id);
                        MessageBox.Show("Deletado com sucesso");
                        DataShow();
                    }
                }
            }
            else if (e.ColumnIndex == COLUMN_CANDIDATOS)
            {

            }
        }

        private void CategoriasDialog_Load(object sender, EventArgs e)
        {
            DataShow();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 0 || textBox2.Text.Length == 0)
            {
                MessageBox.Show("Preencha nome e descricao");
                return;
            }

            try
            {
                using (var command = ModuloConexao.Conectar().CreateCommand())
                {
                    command.CommandText = "INSERT INTO CATEGORIAS (IDCATEGORIA, NOME, DESCRICAO) VALUES (SEQ_CATEGORIA.NEXTVAL, :NOME, :DESCRICAO)";
                    command.Parameters.Add("NOME", OracleDbType.Varchar2).Value = textBox1.Text.ToUpper().Trim();
                    command.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = textBox2.Text.ToUpper().Trim();
                    if (!(command.ExecuteNonQuery() > 0))
                    {
                        MessageBox.Show("Erro ao inserir categoria");
                    }
                    else
                    {
                        DataShow();
                        textBox1.Text = String.Empty;
                        textBox2.Text = String.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.DataShow();
        }
    }
}
