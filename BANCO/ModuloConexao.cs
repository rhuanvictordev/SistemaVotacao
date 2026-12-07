using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVotacao.BANCO
{
    public static class ModuloConexao
    {
        public static OracleConnection Conectar()
        {
            try
            {
                OracleConnection con = new OracleConnection(ConfigurationManager.AppSettings["bancoString"]);
                con.Open();
                return con;
            }
            catch(Exception ex)
            {
                Console.WriteLine("Erro de conexao com o banco de dados: " + ex.Message);
                return null;
            }
        }

    }
}
