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
    public partial class ReportDialog : BaseDialog
    {
        private const int COLUMN_CATEGORIA = 0;
        private const int COLUMN_GANHADOR = 1;
        private const int COLUMN_QTD_VOTOS = 2;
        private const int COLUMN_PERCENT = 3;
        private const int COLUMN_COUNT = 4;

        public ReportDialog()
        {
            InitializeComponent();
        }

        private Color GetCategoryColor(int index)
        {
            switch (index)
            {
                case 1: return Color.LightBlue;
                case 2: return Color.LightGreen;
                case 3: return Color.LightYellow;
                case 4: return Color.LightPink;
                case 5: return Color.LightSalmon;
                case 6: return Color.LightCyan;
                case 7: return Color.LightGoldenrodYellow;
                case 8: return Color.LightCoral;
                case 9: return Color.LightSeaGreen;
                case 10: return Color.LightSkyBlue;
                case 11: return Color.PaleGreen;
                case 12: return Color.PaleTurquoise;
                case 13: return Color.PeachPuff;
                case 14: return Color.MistyRose;
                case 15: return Color.Thistle;
                case 16: return Color.Wheat;
                case 17: return Color.Lavender;
                case 18: return Color.Honeydew;
                case 19: return Color.Moccasin;
                case 20: return Color.PapayaWhip;
                default: return Color.White;
            }
        }

        public void DataShow()
        {
            dataGridView1.Rows.Clear();
            dataGridView1.SuspendLayout();
            var lista = Votacao.ShowResultado(Connection);
            if (lista.Count > 0)
            {
                int indexCat = 0;
                string atualCat = "";
                foreach (var item in lista)
                {
                    if (atualCat != item.Categoria)
                    {
                        atualCat = item.Categoria;
                        indexCat++;
                    }

                    object[] row = new object[COLUMN_COUNT];
                    row[COLUMN_CATEGORIA] = item.Categoria + "     ";
                    row[COLUMN_GANHADOR] = item.Setor + "  -  " + item.Ganhador;
                    row[COLUMN_QTD_VOTOS] = item.QtdVotos;
                    row[COLUMN_PERCENT] = item.Percent;
                    int index = dataGridView1.Rows.Add(row);
                    dataGridView1.Rows[index].Height = 50;
                    dataGridView1.Rows[index].DefaultCellStyle.BackColor = GetCategoryColor(indexCat);

                    if (atualCat == "")
                        atualCat = item.Categoria;
                }
            }
            else
            {
                object[] row = new object[COLUMN_COUNT];
                row[COLUMN_CATEGORIA] = "     ";
                row[COLUMN_GANHADOR] = "       NENHUM VOTO ATÉ O MOMENTO";
                row[COLUMN_QTD_VOTOS] = "    ";
                row[COLUMN_PERCENT] = "    ";
                int index = dataGridView1.Rows.Add(row);
                dataGridView1.Rows[index].Height = 80;
                dataGridView1.Rows[index].DefaultCellStyle.SelectionBackColor = Color.White;
                dataGridView1.Rows[index].DefaultCellStyle.SelectionForeColor = Color.Black;
            }
            dataGridView1.ResumeLayout();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReportDialog_Load(object sender, EventArgs e)
        {
            DataShow();
        }
    }
}
