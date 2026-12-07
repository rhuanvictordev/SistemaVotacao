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
    public partial class CategoriaCandidatosDialog : BaseDialog
    {

        private const int COLUMN_OPERARIO = 0;
        private const int COLUMN_SETOR = 1;
        private const int COLUMN_ATIVO = 2;
        private const int COLUMN_COUNT = 3;
        private bool funcaoCheckAll = true;

        public CategoriaCandidatosDialog()
        {
            InitializeComponent();
        }

        public void LoadCategorias()
        {
            comboBox1.Items.Clear();
            var lista = Categoria.Listar(Connection).ToArray();
            lista = lista.OrderBy(x => x.ID).ToArray();
            comboBox1.Items.AddRange(lista.Select(x => (x.ID+"-"+x.Nome)).ToArray());
        }

        private void DataShow()
        {
            dataGridView1.Rows.Clear();
            var lista = CategoriaCandidato.Listar(Connection,comboBox1.Text.Split('-')[0].ToString());
            lista = lista.OrderByDescending(x => x.IdCategoria).ToList();
            Operario o = new Operario();
            foreach (var cc in lista) 
            {
                object[] row = new object[COLUMN_COUNT];
                if (o.LoadMatricula(Connection, cc.Matricula))
                {
                    row[COLUMN_OPERARIO] = cc.Matricula + " - " + o.Nome;
                    row[COLUMN_SETOR] = o.Setor;
                }
                else
                {
                    row[COLUMN_OPERARIO] = cc.Matricula;
                    row[COLUMN_SETOR] = "Setor nao encontrado";
                }
                row[COLUMN_ATIVO] = cc.Ativo == 'S' ? true : false;
                dataGridView1.Rows.Add(row);
            }
        }

        private void CategoriaCandidatosDialog_Load(object sender, EventArgs e)
        {
            LoadCategorias();
        }

        private void comboBox1_TextChanged(object sender, EventArgs e)
        {
            DataShow();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == String.Empty || comboBox1.Text == "")
                return;

            string id = comboBox1.Text.Split('-')[0];


            CategoriaCandidato.DeleteCandidatos(Connection,id);
            
            var operarios = SistemaVotacao.MODELS.Operario.Listar(Connection);
            foreach (var o in operarios) 
            {
                CategoriaCandidato cat = new CategoriaCandidato()
                {
                    Matricula = o.Matricula,
                    IdCategoria = int.Parse(id),
                    Ativo = 'S'
                };
                cat.Save(Connection);
            }

            this.DataShow();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == String.Empty || comboBox1.Text == "")
                return;

            string id = comboBox1.Text.Split('-')[0];
            CategoriaCandidato.DeleteCandidatos(Connection, id);

            this.DataShow();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == String.Empty || comboBox1.Text == "")
                return;

            string id = comboBox1.Text.Split('-')[0];
            CategoriaCandidato.DeleteCandidatos(Connection, id);

            dataGridView1.EndEdit();
            dataGridView1.CommitEdit(new DataGridViewDataErrorContexts());
            dataGridView1.EndEdit();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string catId = id;
                string matricula = row.Cells[COLUMN_OPERARIO].Value.ToString().Split('-')[0].Trim();
                bool ativo = (bool)row.Cells[COLUMN_ATIVO].Value;
                CategoriaCandidato cat = new CategoriaCandidato()
                {
                    IdCategoria = int.Parse(id),
                    Matricula = matricula,
                    Ativo = ativo ? 'S' : 'N',
                };
                cat.Save(Connection);
            }

            MessageBox.Show("Alterações salvas com sucesso");
            this.DataShow();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows) 
            {
                dataGridView1.Rows[row.Index].Cells[COLUMN_ATIVO].Value = funcaoCheckAll;
            }
            funcaoCheckAll = !funcaoCheckAll;
        }
    }
}
