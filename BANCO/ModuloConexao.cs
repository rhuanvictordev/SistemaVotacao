using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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

        public static bool TestarConexaoOracle(OracleConnection conn)
        {
            if (conn == null || conn.State != ConnectionState.Open)
                return false;

            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT 1 FROM DUAL";
                    command.ExecuteScalar();
                    return true;
                }
            }
            catch (OracleException)
            {
                return false;
            }
        }

    }
}
