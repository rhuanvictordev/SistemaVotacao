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
    public partial class EleitoresDialog : BaseDialog
    {
        private const int COLUMN_ID = 0;
        private const int COLUMN_MATRICULA = 1;
        private const int COLUMN_CPF = 2;
        private const int COLUMN_NOME = 3;
        private const int COLUMN_SETOR = 4;
        private const int COLUMN_COUNT = 5;

        public EleitoresDialog()
        {
            InitializeComponent();
        }

        private void EleitoresDialog_Load(object sender, EventArgs e)
        {
            this.DataShow();
        }

        private void DataShow()
        {
            tbl1.Rows.Clear();
            tbl1.SuspendLayout();
            var list = Operario.Listar(Connection);
            foreach (var item in list) 
            {
                var row = new object[COLUMN_COUNT];
                row[COLUMN_ID] = item.Id;
                row[COLUMN_MATRICULA] = item.Matricula;
                row[COLUMN_NOME] = item.Nome;
                row[COLUMN_SETOR] = item.Setor;
                tbl1.Rows.Add(row);
            }
            tbl1.ResumeLayout();
        }
    }
}
