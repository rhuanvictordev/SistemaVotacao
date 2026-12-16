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

        private const int COLUMN_NOME = 0;
        private const int COLUMN_PARTIDO = 1;
        private const int COLUMN_ATIVO = 2;
        private const int COLUMN_REMOVER = 3;
        private const int COLUMN_COUNT = 4;

        private Categoria categoriaSelecionada {  get; set; }
        private bool funcaoCheckAll = true;

        public CategoriaCandidatosDialog(Categoria cat)
        {
            InitializeComponent();
            this.categoriaSelecionada = cat;
        }

        public void LoadCategorias()
        {
            lblCategoria.Text = categoriaSelecionada.Nome;
            DataShow();
        }

        private void DataShow()
        {
            dataGridView1.Rows.Clear();
            var lista = CategoriaCandidato.Listar(Connection,categoriaSelecionada.ID.ToString());
            lista = lista.OrderByDescending(x => x.IdCategoria).ToList();
            Operario o = new Operario();
            foreach (var cc in lista) 
            {
                object[] row = new object[COLUMN_COUNT];
                if (o.LoadMatricula(Connection, cc.Matricula))
                {
                    row[COLUMN_NOME] = cc.Matricula + " - " + o.Nome;
                    row[COLUMN_PARTIDO] = o.Setor;
                }
                else
                {
                    row[COLUMN_NOME] = cc.Matricula;
                    row[COLUMN_PARTIDO] = "Partido não encontrado";
                }
                row[COLUMN_ATIVO] = cc.Ativo == 'S' ? true : false;
                row[COLUMN_REMOVER] = "X";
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
            CategoriaCandidato.DeleteCandidatos(Connection,categoriaSelecionada.ID.ToString());
            
            var operarios = SistemaVotacao.MODELS.Operario.Listar(Connection);
            foreach (var o in operarios) 
            {
                CategoriaCandidato cat = new CategoriaCandidato()
                {
                    Matricula = o.Matricula,
                    IdCategoria = int.Parse(categoriaSelecionada.ID.ToString()),
                    Ativo = 'S'
                };
                cat.Save(Connection);
            }

            this.DataShow();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CategoriaCandidato.DeleteCandidatos(Connection, categoriaSelecionada.ID.ToString());
            this.DataShow();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CategoriaCandidato.DeleteCandidatos(Connection, categoriaSelecionada.ID.ToString());

            dataGridView1.EndEdit();
            dataGridView1.CommitEdit(new DataGridViewDataErrorContexts());
            dataGridView1.EndEdit();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                string catId = categoriaSelecionada.ID.ToString();
                string matricula = row.Cells[COLUMN_NOME].Value.ToString().Split('-')[0].Trim();
                bool ativo = (bool)row.Cells[COLUMN_ATIVO].Value;
                CategoriaCandidato cat = new CategoriaCandidato()
                {
                    IdCategoria = int.Parse(categoriaSelecionada.ID.ToString()),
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

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (e.ColumnIndex == COLUMN_REMOVER)
            {
                string matricula = dataGridView1.Rows[e.RowIndex].Cells[COLUMN_NOME].Value.ToString().Split('-')[0].Trim();

                if (CategoriaCandidato.RemoverCandidatoDaCategoria(Connection, this.categoriaSelecionada.ID, matricula))
                {
                    MessageBox.Show("Removido com sucesso!");
                    this.DataShow();
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            var candidatosAtuais = CategoriaCandidato.Listar(Connection, categoriaSelecionada.ID.ToString());
            var operarios = SistemaVotacao.MODELS.Operario.Listar(Connection);

            operarios = operarios
                .Where(x => !string.IsNullOrEmpty(x.CodigoVoto))
                .ToList();

            var delta = operarios
                .Where(x => !candidatosAtuais.Any(c => c.Matricula == x.Matricula))
                .ToList();

            int countAdicionados = 0;
            foreach (var item in delta)
            {
                CategoriaCandidato c = new CategoriaCandidato();
                c.IdCategoria = categoriaSelecionada.ID;
                c.Ativo = 'S';
                c.Matricula = item.Matricula;
                c.Save(Connection);
                countAdicionados++;
            }
            if (countAdicionados > 0)
                MessageBox.Show($"Adicionado mais {countAdicionados} candidato(s) à categoria atual.", "Sucesso");
            else
                MessageBox.Show($"Nenhum candidato recém cadastrado foi encontrado", "Informação");
            DataShow();
        }
    }
}
