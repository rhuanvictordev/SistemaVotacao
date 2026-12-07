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


        public class ResultadoVotacao 
        {
            public string Categoria { get; set; }
            public string Setor { get; set; }
            public string Ganhador { get; set; }
            public int QtdVotos { get; set; }
            public string Percent { get; set; }
        }


        public static List<ResultadoVotacao> ShowResultado(OracleConnection conn)
        { 
            List<ResultadoVotacao> result = new List<ResultadoVotacao>();
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText =
                    @"SELECT
                    CATEGORIA,
                    OPERARIO,
                    SETOR,
                    TOTAL_VOTOS,
                    ROUND((TOTAL_VOTOS / TOTAL_GERAL) * 100, 2) || '%' AS PERCENTUAL
                    FROM (
                    SELECT
                    C.NOME AS CATEGORIA,
                    O.NOME AS OPERARIO,
                    O.SETOR AS SETOR,
                    COUNT(*) AS TOTAL_VOTOS,
                    SUM(COUNT(*)) OVER (PARTITION BY C.NOME) AS TOTAL_GERAL,
                    RANK() OVER (
                    PARTITION BY C.NOME
                    ORDER BY COUNT(*) DESC
                    ) AS POSICAO
                    FROM VOTACOES V
                    INNER JOIN CATEGORIAS C ON C.IDCATEGORIA = V.IDCATEGORIA
                    INNER JOIN OPERARIOS O ON O.MATRICULA = V.MATRICULA_VOTADA
                    GROUP BY C.NOME, O.NOME, O.SETOR
                    )
                    WHERE POSICAO = 1
                    ORDER BY CATEGORIA";

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read()) 
                        {
                            result.Add( new ResultadoVotacao()
                            {
                                Categoria = reader.GetString(0),
                                Ganhador = reader.GetString(1),
                                Setor = reader.GetString(2),
                                QtdVotos = reader.GetInt32(3),
                                Percent = reader.GetString(4)
                            });
                        }
                    }
                    return result;
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
                return new List<ResultadoVotacao>();
            }
        }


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
