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
            Connection = ModuloConexao.Conectar();
        }

        public void Show(BaseDialog parent)
        {
            this.Connection = parent.Connection;
            this.Show();
        }

        public void ShowDialog(BaseDialog parent)
        {
            this.Connection = parent.Connection;
            this.Show();
        }
    }
}
