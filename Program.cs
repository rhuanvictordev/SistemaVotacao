using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVotacao
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            OracleConnection conn = ModuloConexao.Conectar();
            if (conn == null)
            {
                MessageBox.Show("Erro de conexão com o banco de dados");
                return;
            }
            else 
            {
                Application.Run(new MenuDialog(conn));
            }
        }
    }
}
