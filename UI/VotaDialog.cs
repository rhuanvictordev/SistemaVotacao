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

        private Operario opSelecionado = null;

        List<CategoriaCandidato.CandidatoAtivo> listCandidatos = new List<CategoriaCandidato.CandidatoAtivo>();

        public VotaDialog(Categoria cat, string mat, bool ultimo)
        {
            InitializeComponent();
            this.CategoriaVotando = cat;
            this.MatriculaVotadora = mat;
            //label1.Visible = ultimo;

            lblDescricao.AutoSize = false;
            lblDescricao.Width = this.ClientSize.Width - 40;
            lblDescricao.Height = 100;
            lblDescricao.Location = new Point(20, lblDescricao.Location.Y);

            listCandidatos = CategoriaCandidato.ListarCandidatos(Connection, CategoriaVotando.ID.ToString());
        }

        /*private void LoadData()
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
        }*/

        private void LoadData2()
        {
            lblNome.Text = CategoriaVotando.Nome;
            lblDescricao.Text = CategoriaVotando.Descricao;
        }

        private void VotaDialog_Load(object sender, EventArgs e)
        {
            LoadData2();
            panel2.Visible = false;
        }

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void flow1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddNumber("1");
        }

        private void AddNumber(string n)
        {
            opSelecionado = null;
            pictureBox1.Image = null;

            if (lblCodigo.Text.Length > 5)
                lblCodigo.Text = String.Empty;
            lblCodigo.Text = (lblCodigo.Text) + n;

            lblNomeCandidato.Text = String.Empty;
            lblSetorCandidato.Text = String.Empty;
            panel2.Visible = false;


            if (lblCodigo.Text.Length > 1) {
                Operario o = new Operario();
                if (o.LoadCodVoto(Connection, lblCodigo.Text)) 
                {
                    bool existe = listCandidatos.Where(x => x.Matricula == o.Matricula).Count() > 0;
                    if (existe)
                    {
                        opSelecionado = o;
                        lblNomeCandidato.Text = o.Nome.ToUpper();
                        lblSetorCandidato.Text = o.Setor.ToUpper();
                        panel2.Visible = true;
                        try
                        {
                            var imagemBytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, o.ImagemPath));

                            //carrega a imagem sem manter o vinculo com o arquivo
                            using (MemoryStream stream = new MemoryStream(imagemBytes))
                            using (Image imagem = Image.FromStream(stream))
                            {
                                Image imagemAnterior = pictureBox1.Image;
                                pictureBox1.Image = new Bitmap(imagem);
                                imagemAnterior?.Dispose();
                            }
                        }
                        catch
                        {
                            pictureBox1.Image = null;
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddNumber("2");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddNumber("3");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddNumber("4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddNumber("5");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddNumber("6");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            AddNumber("7");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            AddNumber("8");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            AddNumber("9");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AddNumber("0");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            /*if (lblCodigo.Text.Length > 0)
                lblCodigo.Text = lblCodigo.Text.Substring(0, lblCodigo.Text.Length - 1);*/
                lblCodigo.Text = String.Empty;
            panel2.Visible = false;

            lblNomeCandidato.Text = String.Empty;
            lblSetorCandidato.Text = String.Empty;

            opSelecionado = null;
            pictureBox1.Image = null;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (opSelecionado != null) 
            {
                Votacao voto = new Votacao()
                {
                    DataVotacao = DateTime.Now.Date,
                    IdCategoria = this.CategoriaVotando.ID,
                    MatriculaVotada = opSelecionado.Matricula,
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
            }
        }
    }
}
