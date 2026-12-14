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
    public partial class OperariosDialog : BaseDialog
    {
        private const int COLUMN_ID = 0;
        private const int COLUMN_SETOR = 1;
        private const int COLUMN_MATRICULA = 2;
        private const int COLUMN_CPF = 3;
        private const int COLUMN_NR_CANDIDATO = 4;
        private const int COLUMN_NOME = 5;
        private const int COLUMN_EXCLUIR = 6;
        private const int COLUMN_COUNT = 7;

        private bool editandoOperario = false;
        private int IdOperarioEditando = -1;

        private byte[] imagemBytes;

        public OperariosDialog()
        {
            InitializeComponent();
        }

        private void OperariosDialog_Load(object sender, EventArgs e)
        {
            DataShow();
            Editando(false);
        }

        private void Editando(bool editando, int idEditando = -1)
        {
            if (editando)
            {
                btnAdd.Text = "Salvar";
                editandoOperario = true;
            }
            else
            {
                uxMatricula.Text = String.Empty;
                uxNome.Text = String.Empty;
                uxCodVoto.Text = String.Empty;
                uxSetor.Text = String.Empty;
                uxCPF.Text = String.Empty;
                btnAdd.Text = "Adicionar";
                pictureBox1.Image = null;
                editandoOperario = false;
            }

            this.IdOperarioEditando = idEditando;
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
                row[COLUMN_NR_CANDIDATO] = item.CodigoVoto;
                row[COLUMN_NOME] = item.Nome;
                row[COLUMN_EXCLUIR] = "Excluir";
                int index = tbl.Rows.Add(row);
                tbl.Rows[index].Height = 26;
            }
            tbl.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (uxNome.Text.Trim().Length < 1 || uxSetor.Text.Trim().Length < 1 || uxMatricula.Text.Trim().Length < 1 || uxCodVoto.Text.Trim().Length < 1 || pictureBox1.Image == null || uxCPF.Text.Trim().Length < 3)
            {
                MessageBox.Show("Preencha todos os campos e selecione uma imagem!");
                return;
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
                    ImagemPath = imgPath,
                    First3_CPF = uxCPF.Text.Trim(),
                };

                if (o.Save(Connection))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(caminhoFisico));
                    using (MemoryStream stream = new MemoryStream())
                    {
                        pictureBox1.Image.Save(stream, ImageFormat.Jpeg);
                        File.WriteAllBytes(caminhoFisico, stream.ToArray());
                    }
                    MessageBox.Show("Salvo com sucesso");
                    Editando(false);
                    DataShow();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro ao salvar operador");
            }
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
                    if (o.Delete(Connection))
                    {
                        MessageBox.Show("Operário removido com sucesso!", "Informação");
                        DataShow();
                        Editando(false);
                        tbl.Rows.Clear();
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
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Imagens (*.jpg;*.png)|*.jpg;*.png";

                if (dialog.ShowDialog() == DialogResult.OK)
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

        private void tbl_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Operario o = new Operario();
            int id = int.Parse(tbl.Rows[e.RowIndex].Cells[COLUMN_ID].Value.ToString());
            if (o.Load(Connection, id))
            {
                uxMatricula.Text = o.Matricula;
                uxNome.Text = o.Nome;
                uxSetor.Text = o.Setor;
                uxCodVoto.Text = o.CodigoVoto;
                uxCPF.Text = o.First3_CPF;
                Editando(true, o.Id);

                try
                {
                    imagemBytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, o.ImagemPath));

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

        private void OperariosDialog_Click(object sender, EventArgs e)
        {
            uxSetor.Text = String.Empty;
            uxNome.Text = String.Empty;
            uxCPF.Text = String.Empty;
            uxMatricula.Text= String.Empty;
            uxCodVoto.Text= String.Empty;
            tbl.ClearSelection();
            pictureBox1.Image = null;
            Editando(false);
        }
    }
}
