using SistemaVotacao.MODELS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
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

            lblDescricao.AutoSize = false;
            lblDescricao.Width = this.ClientSize.Width - 40;
            lblDescricao.Height = 100;
            lblDescricao.Location = new Point(20, lblDescricao.Location.Y);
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
                        Font = new Font("Calibri", 10, FontStyle.Bold),
                        AutoSize = false,
                        Width = flow1.ClientSize.Width,
                        Height = 20,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Margin = new Padding(2, 6, 2, 6)
                    };
                    lblSetor.BackColor = Color.Gray;
                    lblSetor.ForeColor = Color.White;

                    flow1.Controls.Add(lblSetor);
                }

                Button btn = new Button()
                {
                    Size = new Size(150, 70),
                    Font = new Font("Calibri", 10, FontStyle.Bold),
                    Tag = c.Matricula,
                    Text = c.Nome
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
                    try
                    {
                        string path = Path.Combine(AppContext.BaseDirectory, "som.wav");
                        SoundPlayer player = new SoundPlayer(path);
                        player.Play();
                    }
                    catch { }
                    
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
