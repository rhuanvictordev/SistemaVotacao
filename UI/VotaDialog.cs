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
    public partial class VotaDialog : BaseDialog
    {   
        public string MatriculaVotadora { get; set; }
        private Categoria CategoriaVotando { get; set; }

        public VotaDialog(Categoria cat, string mat, bool ultimo)
        {
            InitializeComponent();
            this.CategoriaVotando = cat;
            this.MatriculaVotadora = mat;
            label1.Visible = ultimo;
        }

        private void LoadData()
        {
            lblNome.Text = CategoriaVotando.Nome;
            lblDescricao.Text = CategoriaVotando.Descricao;

            flow1.Controls.Clear();

            flow1.AutoScroll = true;
            flow1.WrapContents = true;
            flow1.FlowDirection = FlowDirection.LeftToRight;

            var listCandidatos = CategoriaCandidato
                .ListarCandidatos(Connection, CategoriaVotando.ID.ToString());

            string setorAtual = null;

            foreach (var c in listCandidatos.OrderBy(x => x.Setor).ThenBy(x => x.Nome))
            {
                if (setorAtual != c.Setor)
                {
                    setorAtual = c.Setor;

                    Label lblSetor = new Label()
                    {
                        Text = setorAtual,
                        Font = new Font("Arial", 16, FontStyle.Bold),
                        AutoSize = false,
                        Width = flow1.ClientSize.Width,
                        Height = 40,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Margin = new Padding(0, 15, 0, 5)
                    };

                    flow1.Controls.Add(lblSetor);
                }

                Button btn = new Button()
                {
                    Size = new Size(200, 100),
                    Font = new Font("Arial", 14),
                    Tag = c.Matricula,
                    Text = c.Setor + " - " + c.Matricula + " - " + c.Nome
                };

                btn.Click += (sender, e) =>
                {
                    Button botao = (Button)sender;

                    Votacao voto = new Votacao()
                    {
                        DataVotacao = DateTime.Now.Date,
                        IdCategoria = this.CategoriaVotando.ID,
                        MatriculaVotada = botao.Tag.ToString(),
                        MatriculaVotadora = this.MatriculaVotadora
                    };

                    voto.Save(Connection);
                    this.Close();
                };

                flow1.Controls.Add(btn);
            }
        }

        private void VotaDialog_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void flow1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
