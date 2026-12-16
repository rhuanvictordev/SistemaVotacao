using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using System;
using System.Collections.Generic;
using System.IO;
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
                MessageBox.Show("Erro ao conectar-se com o banco de dados");
                return;
            }

            try
            {
                string pastaUSERDATA = Path.Combine(AppContext.BaseDirectory, "USERDATA");
                if (!Directory.Exists(pastaUSERDATA))
                    Directory.CreateDirectory(pastaUSERDATA);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            Application.Run(new MenuDialog(conn));
        }
    }
}
