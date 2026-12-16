using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVotacao.MODELS
{
    public class CategoriaCandidato
    {
        public int IdCategoria { get; set; }
        public string Matricula { get; set; }
        public char Ativo { get; set; }

        public class CandidatoAtivo 
        {
            public int IdCategoria { get; set; }
            public string Matricula { get; set; }
            public string Setor { get; set; }
            public string Nome { get; set; }
        }


        public static bool RemoverCandidatoDaCategoria(OracleConnection conn, int Idcategoria, string matricula)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    command.CommandText = "DELETE FROM CATEGORIA_CANDIDATOS WHERE IDCATEGORIA = :IDCAT AND MATRICULA = :MAT";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = Idcategoria;
                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = matricula;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return false;
            }
        }

        public bool Save(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "INSERT INTO CATEGORIA_CANDIDATOS (IDCATEGORIA, MATRICULA, ATIVO) VALUES (:IDCAT, :MAT, :ATV)";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = this.IdCategoria;
                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = this.Matricula;
                    command.Parameters.Add("ATV", OracleDbType.Char).Value = this.Ativo;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return false;
            }
        }

        public static List<CandidatoAtivo> ListarCandidatos(OracleConnection conn, string idCat)
        {
            List<CandidatoAtivo> result = new List<CandidatoAtivo>();
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT CC.IDCATEGORIA, CC.MATRICULA, O.SETOR, O.NOME FROM CATEGORIA_CANDIDATOS CC INNER JOIN OPERARIOS O ON O.MATRICULA = CC.MATRICULA WHERE cc.ativo = 'S' AND cc.idcategoria = :IDCAT";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = idCat;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CandidatoAtivo ca = new CandidatoAtivo();
                            ca.IdCategoria = int.Parse(idCat);
                            ca.Matricula = reader[1].ToString();
                            ca.Setor = reader[2].ToString();
                            ca.Nome = reader[3].ToString();
                            result.Add(ca);
                        }
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }


        public static List<CategoriaCandidato> Listar(OracleConnection conn, string idCat)
        {
            List<CategoriaCandidato> result = new List<CategoriaCandidato>();
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDCATEGORIA, MATRICULA, ATIVO FROM CATEGORIA_CANDIDATOS WHERE IDCATEGORIA = :IDCAT";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = idCat;
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CategoriaCandidato cc = new CategoriaCandidato();
                            cc.IdCategoria = int.Parse(idCat);
                            cc.Matricula = reader[1].ToString();
                            cc.Ativo = (reader[2].ToString() == "S") ? 'S' : 'N';
                            result.Add(cc);
                        }
                        return result;
                    }
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.StackTrace);
                return null;
            }
        }

        public static void DeleteCandidatos(OracleConnection conn, string categoriaID)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "DELETE FROM CATEGORIA_CANDIDATOS WHERE IDCATEGORIA = :IDCAT";
                    command.Parameters.Add("IDCAT", OracleDbType.Int32).Value = categoriaID;
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.StackTrace);
            }
        }
    }
}
