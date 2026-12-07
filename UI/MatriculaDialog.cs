using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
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
            if (lblMatricula.Text.Length > 5)
                lblMatricula.Text = String.Empty;
            lblMatricula.Text = (lblMatricula.Text) + n;

            btnAvancar.Visible = false;
            _logado = false;

            label1.ForeColor = Color.Black;
            label1.BackColor = Label.DefaultBackColor;
            label1.Text = "Informe sua matrícula";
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
            _logado = false;
            btnAvancar.Visible = false;

            string mat = lblMatricula.Text;
            using (var command = ModuloConexao.Conectar().CreateCommand())
            {
                command.CommandText = "SELECT NOME FROM OPERARIOS WHERE MATRICULA = :matricula";
                command.Parameters.Add("matricula", OracleDbType.Varchar2).Value = mat;
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        label1.Text = reader[0].ToString();
                        _logado = true;
                        panel1.Visible = false;
                        btnAvancar.Visible = true;
                    }
                    else
                    {
                        label1.Text = "Matrícula não encontrada";
                        label1.ForeColor = Color.White;
                        label1.BackColor = Color.Red;
                    }
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (lblMatricula.Text.Length > 0)
                lblMatricula.Text = lblMatricula.Text.Substring(0, lblMatricula.Text.Length - 1);

            _logado = false;
            btnAvancar.Visible = false;
            label1.ForeColor = Color.Black;
            label1.BackColor = Label.DefaultBackColor;
            label1.Text = String.Empty;
            label1.Text = "Informe sua matrícula";
        }

        private void btnAvancar_Click(object sender, EventArgs e)
        {
            if (_logado) 
            {
                this.menu.MatriculaVotando = lblMatricula.Text;
                this.menu.Nome = label1.Text;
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
