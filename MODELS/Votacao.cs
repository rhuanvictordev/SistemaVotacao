using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVotacao.MODELS
{
    public class Votacao
    {
        public int Id { get; set; }
        public int IdCategoria { get; set; }
        public string MatriculaVotadora { get; set; }
        public string MatriculaVotada { get; set; }
        public DateTime? DataVotacao { get; set; }


        public static bool ApagarHistoricoVotos(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "DELETE FROM VOTACOES";
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool DeleteTodosVotosDaMatriculaVotada(OracleConnection conn, string votador)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "DELETE FROM VOTACOES WHERE MATRICULA_VOTADOR = :MAT";
                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = votador;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }


        public bool Save(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "INSERT INTO VOTACOES (IDVOTACAO, IDCATEGORIA, MATRICULA_VOTADOR, MATRICULA_VOTADA, DATA_VOTADO) VALUES (SEQ_VOTACAO.NEXTVAL, :IDCAT, :MA_VOTADOR, :MA_VOTADO, :DAT)";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = this.IdCategoria;
                    command.Parameters.Add("MA_VOTADOR", OracleDbType.Varchar2).Value = this.MatriculaVotadora;
                    command.Parameters.Add("MA_VOTADO", OracleDbType.Char).Value = this.MatriculaVotada;
                    command.Parameters.Add("DAT", OracleDbType.Date).Value = this.DataVotacao;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return false;
            }
        }

    }
}
