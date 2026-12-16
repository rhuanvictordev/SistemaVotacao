using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using SistemaVotacao.MODELS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace SistemaVotacao.UI
{
    public partial class EleitoresCandidatosDialog : BaseDialog
    {
        private const int COLUMN_ID = 0;
        private const int COLUMN_SETOR = 1;
        private const int COLUMN_MATRICULA = 2;
        private const int COLUMN_NOME = 3;
        private const int COLUMN_CPF = 4;
        private const int COLUMN_CODIGO = 5;
        private const int COLUMN_EDITAR = 6;
        private const int COLUMN_EXCLUIR = 7;
        private const int COLUMN_COUNT = 8;

        private bool editandoOperario = false;
        private int IdOperarioEditando = -1;

        private byte[] imagemBytes;

        public EleitoresCandidatosDialog()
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
                row[COLUMN_CPF] = item.First3_CPF;
                row[COLUMN_CODIGO] = item.CodigoVoto;
                row[COLUMN_NOME] = item.Nome;
                row[COLUMN_EDITAR] = "Editar";
                row[COLUMN_EXCLUIR] = "Excluir";
                int index = tbl.Rows.Add(row);
                tbl.Rows[index].Height = 26;
            }
            tbl.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
        }

        private void tbl_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1)
                return;

            if (e.ColumnIndex == COLUMN_EXCLUIR)
            {
                int id = int.Parse(tbl.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString());
                Operario o = new Operario();
                if (o.Load(Connection, id))
                {
                    if (MessageBox.Show("Tem certeza que deseja excluir este registro?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        if (o.Delete(Connection))
                        {
                            MessageBox.Show("Operário removido com sucesso!", "Informação");
                            DataShow();
                        }
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void tbl_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == COLUMN_EDITAR)
            {
                Operario o = new Operario();
                int id = int.Parse(tbl.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString());
                if (o.Load(Connection, id))
                {
                    CadastroCandidatoDialog dlg = new CadastroCandidatoDialog(o);
                    if (dlg.ShowDialog(this) == DialogResult.Yes)
                    {
                        this.DataShow();
                    }
                }
            }
        }

        private void btnAddCandidato_Click(object sender, EventArgs e)
        {
            CadastroCandidatoDialog dialog = new CadastroCandidatoDialog();
            if (dialog.ShowDialog(this) == DialogResult.Yes)
            {
                this.DataShow();
            }
        }
    }
}
