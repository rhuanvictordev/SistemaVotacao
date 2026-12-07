using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaVotacao.MODELS
{
    public class Operario
    {
        public int Id { get; set; }
        public string Matricula { get; set; }
        public string Nome { get; set; }
        public string Setor { get; set; }


        public bool Save(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "INSERT INTO OPERARIOS (IDOPERARIO, MATRICULA, NOME, SETOR) VALUES (:IDOP, :MAT, :NOME, :SETOR)";
                    command.Parameters.Add("IDOP", OracleDbType.Int32).Value = this.Id;
                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = this.Matricula;
                    command.Parameters.Add("NOME", OracleDbType.Char).Value = this.Nome;
                    command.Parameters.Add("SETOR", OracleDbType.Char).Value = this.Setor;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return false;
            }
        }

        public bool Delete(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "DELETE FROM OPERARIOS WHERE IDOPERARIO = :ID";
                    command.Parameters.Add("ID", OracleDbType.Int32).Value = this.Id;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public bool Load(OracleConnection conn, string id)
        {
            try 
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR FROM OPERARIOS WHERE IDOPERARIO = :ID";
                    command.Parameters.Add("ID", OracleDbType.Char).Value = id;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            this.Id = reader.GetInt32(0);
                            this.Matricula = reader.GetString(1);
                            this.Nome = reader.GetString(2);
                            this.Setor = reader.GetString(3);
                            return true;
                        }
                    }
                }
                return false;
            } catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public bool LoadMatricula(OracleConnection conn, string mat)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR FROM OPERARIOS WHERE MATRICULA = :MAT";
                    command.Parameters.Add("MAT", OracleDbType.Char).Value = mat;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.Id = reader.GetInt32(0);
                            this.Matricula = reader.GetString(1);
                            this.Nome = reader.GetString(2);
                            this.Setor = reader.GetString(3);
                            return true;
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static List<Operario> Listar(OracleConnection conn)
        {
            List<Operario> result = new List<Operario>();
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR FROM OPERARIOS";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Operario
                            {
                                Id = reader.GetInt32(0),
                                Matricula = reader.GetString(1),
                                Nome = reader.GetString(2),
                                Setor = reader.GetString(3)
                            });
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return new List<Operario>();
            }
        }
    }
}
