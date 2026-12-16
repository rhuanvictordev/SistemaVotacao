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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace SistemaVotacao.UI
{
    public partial class BaseDialog : Form
    {
        public OracleConnection Connection { get; set; }

        public BaseDialog()
        {
            InitializeComponent();
        }

        public BaseDialog(OracleConnection conn)
        {
            InitializeComponent();
            this.Connection = conn;
        }

        public void Show(BaseDialog parent)
        {
            if (ModuloConexao.TestarConexaoOracle(parent.Connection))
                Connection = parent.Connection;
            else
                Connection = ModuloConexao.Conectar();

            base.Show();
        }

        public DialogResult ShowDialog(BaseDialog parent)
        {
            if (ModuloConexao.TestarConexaoOracle(parent.Connection))
                Connection = parent.Connection;
            else
                Connection = ModuloConexao.Conectar();

            return base.ShowDialog();
        }
    }
}
