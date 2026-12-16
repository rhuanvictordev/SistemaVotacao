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

namespace SistemaVotacao.UI
{
    public partial class CadastroCandidatoDialog : BaseDialog
    {
        private byte[] imagemBytes { get; set; }
        private Operario operarioEditando = null;
        private int IdOperarioEditando = -1;

        public CadastroCandidatoDialog()
        {
            InitializeComponent();
        }

        public CadastroCandidatoDialog(Operario o)
        {
            InitializeComponent();
            this.operarioEditando = o;
            this.Text = "Editar Cadastro";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Imagens (*.jpg;*.png)|*.jpg;*.png";

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    // Lê o arquivo e armazena na memória
                    imagemBytes = File.ReadAllBytes(dialog.FileName);

                    // Carrega a imagem sem manter vínculo com o arquivo
                    using (MemoryStream stream = new MemoryStream(imagemBytes))
                    using (Image imagem = Image.FromStream(stream))
                    {
                        Image imagemAnterior = pictureBox1.Image;

                        pictureBox1.Image = new Bitmap(imagem);

                        imagemAnterior?.Dispose();
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                if (uxNome.Text.Trim().Length < 1 || uxSetor.Text.Trim().Length < 1 || uxMatricula.Text.Trim().Length < 1 || uxCodVoto.Text.Trim().Length < 1 || uxCPF.Text.Trim().Length < 3)
                {
                    MessageBox.Show("Preencha todos os campos!");
                    return;
                }
            }
            else
            {
                if (uxNome.Text.Trim().Length < 1 || uxSetor.Text.Trim().Length < 1 || uxMatricula.Text.Trim().Length < 1 || uxCPF.Text.Trim().Length < 3)
                {
                    MessageBox.Show("Preencha todos os campos!\nLembre-se de colocar 3 dígitos no CPF");
                    return;
                }

                if (uxCPF.Text.Length > 3)
                {
                    MessageBox.Show("São só 3 dígitos no CPF!");
                    return;
                }
            }

            try
            {
                string matricula = uxMatricula.Text.Trim();
                string imgPath = Path.Combine("USERDATA", "UPLOADS", "IMAGES", $"{matricula}.jpg");
                string caminhoFisico = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imgPath);

                Operario o = new Operario()
                {
                    Id = this.IdOperarioEditando,
                    Matricula = matricula,
                    Nome = uxNome.Text.Trim(),
                    CodigoVoto = uxCodVoto.Text.Trim(),
                    Setor = uxSetor.Text.Trim(),
                    ImagemPath = pictureBox1.Image == null ? null : imgPath,
                    First3_CPF = uxCPF.Text.Trim(),
                };

                if (o.Save(Connection))
                {
                    if (pictureBox1.Image != null)
                    {
                        try
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(caminhoFisico));
                            using (MemoryStream stream = new MemoryStream())
                            {
                                pictureBox1.Image.Save(stream, ImageFormat.Jpeg);
                                File.WriteAllBytes(caminhoFisico, stream.ToArray());
                            }
                        }
                        catch { }
                    }
                    else 
                    {
                        try
                        {
                            if (File.Exists(imgPath))
                                File.Delete(imgPath);
                        }
                        catch { }
                    }
                    MessageBox.Show("Salvo com sucesso");
                    this.DialogResult = DialogResult.Yes;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao salvar candidato");
            }
        }

        private void CadastroCandidatoDialog_Load(object sender, EventArgs e)
        {
            if (operarioEditando != null) 
            {
                btnAdd.Text = "Salvar";
                this.IdOperarioEditando = operarioEditando.Id;
                uxNome.Text = operarioEditando.Nome == null ? "" : operarioEditando.Nome;
                uxMatricula.Text = operarioEditando.Matricula == null ? "" : operarioEditando.Matricula;
                uxCodVoto.Text = operarioEditando.CodigoVoto == null ? "" : operarioEditando.CodigoVoto;
                uxSetor.Text = operarioEditando.Setor == null ? "" : operarioEditando.Setor;
                uxCPF.Text = operarioEditando.First3_CPF == null ? "" : operarioEditando.First3_CPF;
                checkBox1.Checked = operarioEditando.CodigoVoto == "" ? false : true;

                try
                {
                    imagemBytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, operarioEditando.ImagemPath));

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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool marcado = checkBox1.Checked;
            groupBox1.Visible = marcado;
            if (!marcado)
            {
                uxCodVoto.Text = String.Empty;
                pictureBox1.Image = null;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
