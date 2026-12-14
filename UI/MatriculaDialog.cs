using Oracle.ManagedDataAccess.Client;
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
    public partial class MatriculaDialog : BaseDialog
    {

        private bool _logado = false;
        private Operario votador = null;

        public MenuDialog menu { get; set; }

        public MatriculaDialog(MenuDialog menu)
        {
            InitializeComponent();
            this.menu = menu;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddNumber("1");
        }

        private void AddNumber(string n)
        {
            if (uxDigitos.Text.Length > 5)
                uxDigitos.Text = String.Empty;
            uxDigitos.Text = (uxDigitos.Text) + n;

            btnAvancar.Visible = false;
            _logado = false;

            if (votador == null)
            {
                lblMsg.ForeColor = Color.Black;
                lblMsg.BackColor = Label.DefaultBackColor;
                lblMsg.Text = "Informe sua matrícula";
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

        private void button8_Click(object sender, EventArgs e)
        {
            if (votador == null)
            {
                _logado = false;
                btnAvancar.Visible = false;
                string mat = uxDigitos.Text;
                Operario o = new Operario();
                if (o.LoadMatricula(Connection, mat))
                {
                    votador = o;
                    lblMsg.Text = "Olá, " + o.Nome + "!";
                    _logado = true;
                    uxDigitos.Text = String.Empty;
                    lblMsg.Text += Environment.NewLine + Environment.NewLine + "Informe os 3 primeiros dígitos do seu CPF:";
                }
                else
                {
                    lblMsg.Text = "Matrícula não encontrada";
                    lblMsg.ForeColor = Color.White;
                    lblMsg.BackColor = Color.Red;
                    votador = null;
                }
            }
            else {
                if (uxDigitos.Text == votador.First3_CPF)
                {
                    tecladoNumerico.Visible = false;
                    btnAvancar.Visible = true;
                }
                else 
                {
                    votador = null;
                    lblMsg.Text = "CPF INVÁLIDO";
                    lblMsg.ForeColor = Color.White;
                    lblMsg.BackColor = Color.Red;
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (uxDigitos.Text.Length > 0)
                uxDigitos.Text = uxDigitos.Text.Substring(0, uxDigitos.Text.Length - 1);

            if (votador == null)
            {
                _logado = false;
                btnAvancar.Visible = false;
                lblMsg.ForeColor = Color.Black;
                lblMsg.BackColor = Label.DefaultBackColor;
                lblMsg.Text = String.Empty;
                lblMsg.Text = "Informe sua matrícula";
            }
        }

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            if (votador != null) 
            {
                this.menu.MatriculaVotando = votador.Matricula;
                this.menu.Nome = votador.Nome;
                this.DialogResult = DialogResult.Yes;
                this.Close();
            }
        }

        private void lblMatricula_Click(object sender, EventArgs e)
        {

        }

        private void button13_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
