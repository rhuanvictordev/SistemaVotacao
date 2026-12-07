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
    public partial class OperariosDialog : BaseDialog
    {
        private const int COLUMN_ID = 0;
        private const int COLUMN_SETOR = 1;
        private const int COLUMN_MATRICULA = 2;
        private const int COLUMN_NOME = 3;
        private const int COLUMN_EXCLUIR = 4;
        private const int COLUMN_COUNT = 5;

        public OperariosDialog()
        {
            InitializeComponent();
        }

        private void OperariosDialog_Load(object sender, EventArgs e)
        {
            DataShow();
        }

        private void DataShow()
        {
            tbl.Rows.Clear();
            var lista = Operario.Listar(Connection);
            foreach (var item in lista)
            {
                object[] row = new object[COLUMN_COUNT];
                row[COLUMN_ID] = item.Id;
                row[COLUMN_SETOR] = item.Setor;
                row[COLUMN_MATRICULA] = item.Matricula;
                row[COLUMN_NOME] = item.Nome;
                row[COLUMN_EXCLUIR] = "Excluir";
                int index = tbl.Rows.Add(row);
                tbl.Rows[index].Height = 26;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (uxNome.Text.Length < 1 || uxSetor.Text.Length < 1 || uxMatricula.Text.Length < 1)
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            try
            {
                using (var command = ModuloConexao.Conectar().CreateCommand())
                {
                    command.CommandText = "INSERT INTO OPERARIOS (IDOPERARIO, SETOR, MATRICULA, NOME) VALUES (SEQ_OPERARIO.NEXTVAL, :SETOR, :MATRICULA, :NOME)";
                    command.Parameters.Add("SETOR", OracleDbType.Varchar2).Value = uxSetor.Text.ToUpper().Trim();
                    command.Parameters.Add("MATRICULA", OracleDbType.Varchar2).Value = uxMatricula.Text.ToUpper().Trim();
                    command.Parameters.Add("NOME", OracleDbType.Varchar2).Value = uxNome.Text.ToUpper().Trim();
                    if (!(command.ExecuteNonQuery() > 0))
                    {
                        MessageBox.Show("Erro ao inserir operario");
                    }
                    else
                    {
                        DataShow();
                        uxMatricula.Text = String.Empty;
                        uxNome.Text = String.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro");
            }
        }

        private void tbl_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            if (e.ColumnIndex == COLUMN_EXCLUIR)
            {
                var id = tbl.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString();
                Operario o = new Operario();
                if (o.Load(Connection, id))
                {
                    if (o.Delete(Connection))
                    {
                        MessageBox.Show("Removido com sucesso");
                        DataShow();
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
