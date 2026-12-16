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
        public string CodigoVoto { get; set; }
        public string ImagemPath { get; set; }
        public string First3_CPF { get; set; }


        public bool Save(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.BindByName = true;
                    if (this.Id > 0)
                    {
                        command.CommandText = @"UPDATE OPERARIOS SET MATRICULA = :MAT, NOME = :NOME, SETOR = :SETOR, CODIGO_VOTO = :CODIGO_VOTO, IMAGEM = :IMAGEM, FIRST3_CPF = :CPF WHERE IDOPERARIO = :IDOP";
                        command.Parameters.Add("IDOP", OracleDbType.Int32).Value = this.Id;
                    }
                    else
                    {
                        command.CommandText = @"INSERT INTO OPERARIOS (IDOPERARIO, MATRICULA, NOME, SETOR, CODIGO_VOTO, IMAGEM, FIRST3_CPF) VALUES (SEQ_OPERARIO.NEXTVAL, :MAT, :NOME, :SETOR, :CODIGO_VOTO, :IMAGEM, :CPF)";
                    }

                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = this.Matricula;
                    command.Parameters.Add("NOME", OracleDbType.Varchar2).Value = this.Nome;
                    command.Parameters.Add("SETOR", OracleDbType.Varchar2).Value = this.Setor;
                    command.Parameters.Add("CODIGO_VOTO", OracleDbType.Varchar2).Value = this.CodigoVoto;
                    command.Parameters.Add("IMAGEM", OracleDbType.Varchar2).Value = this.ImagemPath;
                    command.Parameters.Add("CPF", OracleDbType.Varchar2).Value = this.First3_CPF;

                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 1:
                        MessageBox.Show("Já existe um operador com esses dados.", "Erro ao salvar operador");
                        break;

                    case 2290:
                    case 2291:
                    case 2292:
                    case 1400:
                        MessageBox.Show(ex.Message, "Erro ao salvar operador");
                        break;

                    default:
                        MessageBox.Show(ex.Message, "Erro ao salvar operador");
                        break;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro");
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
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 2292:
                        MessageBox.Show("Este eleitor/candidato está vinculado em uma categoria ou possui votações registradas em seu nome.\n\nRemova todos os vínculos e tente novamente.");
                        return false;

                    default:
                        MessageBox.Show(ex.Message);
                        return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public bool Load(OracleConnection conn, int id)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = @"
                SELECT IDOPERARIO, MATRICULA, NOME, SETOR, CODIGO_VOTO, IMAGEM, FIRST3_CPF 
                FROM OPERARIOS
                WHERE IDOPERARIO = :ID";

                    command.Parameters.Add("ID", OracleDbType.Int32).Value = id;

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        this.Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                        this.Matricula = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                        this.Nome = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                        this.Setor = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                        this.CodigoVoto = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
                        this.ImagemPath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                        this.First3_CPF = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);

                        return true;
                    }
                }
            }
            catch (Exception ex)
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
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR, CODIGO_VOTO, IMAGEM, FIRST3_CPF FROM OPERARIOS WHERE MATRICULA = :MAT";
                    command.Parameters.Add("MAT", OracleDbType.Varchar2).Value = mat;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            this.Matricula = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                            this.Nome = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                            this.Setor = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                            this.CodigoVoto = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
                            this.ImagemPath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                            this.First3_CPF = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);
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

        public bool LoadCodVoto(OracleConnection conn, string cod)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR, CODIGO_VOTO, IMAGEM, FIRST3_CPF FROM OPERARIOS WHERE CODIGO_VOTO = :COD";
                    command.Parameters.Add("COD", OracleDbType.Varchar2).Value = cod;
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            this.Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                            this.Matricula = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);
                            this.Nome = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                            this.Setor = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
                            this.CodigoVoto = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
                            this.ImagemPath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5);
                            this.First3_CPF = reader.IsDBNull(6) ? string.Empty : reader.GetString(6);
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
                    command.CommandText = "SELECT IDOPERARIO, MATRICULA, NOME, SETOR, CODIGO_VOTO, IMAGEM, FIRST3_CPF FROM OPERARIOS";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Operario
                            {
                                Id = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                Matricula = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                                Nome = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                                Setor = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                                CodigoVoto = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                ImagemPath = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                                First3_CPF = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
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
