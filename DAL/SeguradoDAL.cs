using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaSeguros.Models;

namespace SistemaSeguros.DAL
{
    public class SeguradoDAL
    {
        public int Inserir(Segurado s)
        {
            const string sql = @"INSERT INTO segurado (nome, nif, data_nascimento, morada, telefone, email)
                                  VALUES (@nome, @nif, @dataNascimento, @morada, @telefone, @email);
                                  SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@nome", s.Nome);
                cmd.Parameters.AddWithValue("@nif", s.Nif);
                cmd.Parameters.AddWithValue("@dataNascimento", s.DataNascimento);
                cmd.Parameters.AddWithValue("@morada", (object)s.Morada ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefone", (object)s.Telefone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)s.Email ?? DBNull.Value);

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void Atualizar(Segurado s)
        {
            const string sql = @"UPDATE segurado SET nome=@nome, nif=@nif, data_nascimento=@dataNascimento,
                                  morada=@morada, telefone=@telefone, email=@email
                                  WHERE id_segurado=@id";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@nome", s.Nome);
                cmd.Parameters.AddWithValue("@nif", s.Nif);
                cmd.Parameters.AddWithValue("@dataNascimento", s.DataNascimento);
                cmd.Parameters.AddWithValue("@morada", (object)s.Morada ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@telefone", (object)s.Telefone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)s.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", s.IdSegurado);

                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Remover(int idSegurado)
        {
            const string sql = "DELETE FROM segurado WHERE id_segurado=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSegurado);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Conta quantas apólices estão associadas a este segurado (usado antes de eliminar).</summary>
        public int ContarApolices(int idSegurado)
        {
            const string sql = "SELECT COUNT(*) FROM apolice WHERE id_segurado=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSegurado);
                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public Segurado ObterPorId(int idSegurado)
        {
            const string sql = "SELECT * FROM segurado WHERE id_segurado=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSegurado);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapearSegurado(reader);
                }
            }
            return null;
        }

        public List<Segurado> ListarTodos()
        {
            var lista = new List<Segurado>();
            const string sql = "SELECT * FROM segurado ORDER BY nome";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearSegurado(reader));
                }
            }
            return lista;
        }

        public List<Segurado> Pesquisar(string termo)
        {
            var lista = new List<Segurado>();
            const string sql = @"SELECT * FROM segurado
                                  WHERE nome LIKE @termo OR nif LIKE @termo
                                  ORDER BY nome";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@termo", $"%{termo}%");
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearSegurado(reader));
                }
            }
            return lista;
        }

        private Segurado MapearSegurado(MySqlDataReader reader)
        {
            return new Segurado
            {
                IdSegurado = reader.GetInt32("id_segurado"),
                Nome = reader.GetString("nome"),
                Nif = reader.GetString("nif"),
                DataNascimento = reader.GetDateTime("data_nascimento"),
                Morada = reader.IsDBNull(reader.GetOrdinal("morada")) ? null : reader.GetString("morada"),
                Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? null : reader.GetString("telefone"),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString("email"),
                DataRegisto = reader.GetDateTime("data_registo")
            };
        }
    }
}
