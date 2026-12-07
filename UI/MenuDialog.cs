using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using SistemaVotacao.MODELS;
using SistemaVotacao.UI;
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

namespace SistemaVotacao
{
    public partial class MenuDialog : BaseDialog
    {
        public string MatriculaVotando = "";
        public string Nome = "";

        public MenuDialog(OracleConnection conn)
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Connection != null)
            MessageBox.Show(Connection.ConnectionId, "Conectado ao Oracle");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MatriculaDialog dialog = new MatriculaDialog(this);
            dialog.WindowState = FormWindowState.Maximized;
            if (dialog.ShowDialog() == DialogResult.Yes)
            {
                var categorias = Categoria.Listar(Connection);
                int count = categorias.Count();

                Votacao.DeleteTodosVotosDaMatriculaVotada(Connection, this.MatriculaVotando);
                for(int i=0; i < count; i++)
                {
                    VotaDialog v = new VotaDialog(categorias[i], MatriculaVotando, (count -1 == i));
                    v.WindowState = FormWindowState.Maximized;
                    v.ShowDialog();
                }
                try 
                {
                    string path = Path.Combine(AppContext.BaseDirectory, "fim.wav");
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                } catch 
                { }
            }
            panel1.Visible = false;
        }

        private void MenuDialog_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void MenuDialog_Activated(object sender, EventArgs e)
        {
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            CategoriasDialog dialog = new CategoriasDialog();
            dialog.WindowState = FormWindowState.Maximized;
            dialog.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            CategoriaCandidatosDialog dialog = new CategoriaCandidatosDialog();
            dialog.WindowState = FormWindowState.Maximized;
            dialog.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OperariosDialog dialog = new OperariosDialog();
            dialog.WindowState = FormWindowState.Maximized;
            dialog.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza que deseja excluir todo o histórico de votos?\nEssa ação não pode ser revertida.", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                if (Votacao.ApagarHistoricoVotos(Connection))
                {
                    MessageBox.Show("Apagado");
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ReportDialog dialog = new ReportDialog();
            dialog.WindowState = FormWindowState.Maximized;
            dialog.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void MenuDialog_DoubleClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
            {
                if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
                {
                    if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
                    {
                        if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
                        {
                            if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
                            {
                                if (MessageBox.Show("Mostrar Menu?", "Restrito", MessageBoxButtons.YesNoCancel) == DialogResult.Cancel)
                                {
                                    panel1.Visible = true;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
