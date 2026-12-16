using Oracle.ManagedDataAccess.Client;
using SistemaVotacao.BANCO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaVotacao.MODELS
{
    public class Categoria
    {
        public int ID { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }


        public bool Save(OracleConnection conn)
        {
            try
            {
                using (var command = conn.CreateCommand())
                {
                    if (this.ID > 0)
                    {
                        command.CommandText = "UPDATE CATEGORIAS SET NOME = :NOME, DESCRICAO = :DESCRICAO WHERE IDCATEGORIA = :ID";
                        command.Parameters.Add("ID", OracleDbType.Int32).Value = this.ID;
                    }
                    else
                        command.CommandText = "INSERT INTO CATEGORIAS (IDCATEGORIA, NOME, DESCRICAO) VALUES (SEQ_CATEGORIA.NEXTVAL, :NOME, :DESCRICAO)";

                    command.Parameters.Add("NOME", OracleDbType.Varchar2).Value = this.Nome;
                    command.Parameters.Add("DESCRICAO", OracleDbType.Varchar2).Value = this.Descricao;

                    return command.ExecuteNonQuery() > 0;
                }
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
                    command.CommandText = "DELETE FROM CATEGORIAS WHERE IDCATEGORIA = :ID";
                    command.Parameters.Add("ID", OracleDbType.Int32).Value = this.ID;
                    return command.ExecuteNonQuery() > 0;
                }
            }
            catch (OracleException ex)
            {
                switch (ex.Number)
                {
                    case 02292:
                        MessageBox.Show("Remova todos os candidatos antes de tentar excluir esta categoria!");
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
            using (var command = conn.CreateCommand())
            {
                command.CommandText = "SELECT IDCATEGORIA, NOME, DESCRICAO FROM CATEGORIAS WHERE IDCATEGORIA = :ID";
                command.Parameters.Add("ID", OracleDbType.Int32).Value = id;
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        this.ID = reader.GetInt32(0);
                        this.Nome = reader.GetString(1);
                        this.Descricao = reader.GetString(2);
                        return true;
                    }
                }
            }
            return false;
        }


        public static List<Categoria> Listar(OracleConnection conn)
        {
            List<Categoria> result = new List<Categoria>();
            try
            {
                using (var command = conn.CreateCommand())
                {
                    command.CommandText = "SELECT IDCATEGORIA, NOME, DESCRICAO FROM CATEGORIAS";
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(new Categoria
                            {
                                ID = reader.GetInt32(0),
                                Nome = reader.GetString(1),
                                Descricao = reader.GetString(2)
                            });
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
                return new List<Categoria>();
            }
        }

    }
}

