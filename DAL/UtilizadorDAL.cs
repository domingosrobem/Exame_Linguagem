using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaSeguros.Models;

namespace SistemaSeguros.DAL
{
    public class UtilizadorDAL
    {
        // ── Escrita ────────────────────────────────────────────────

        /// <summary>
        /// Insere um novo utilizador e devolve o ID gerado.
        /// </summary>
        public int Inserir(Utilizador u)
        {
            const string sql = @"INSERT INTO utilizador (nome, email, senha)
                VALUES (@nome, @email, @senha);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@nome", u.Nome);
                cmd.Parameters.AddWithValue("@email", u.Email);
                cmd.Parameters.AddWithValue("@senha", u.Senha);

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// Actualiza nome, email e senha de um utilizador existente.
        /// </summary>
        public void Actualizar(Utilizador u)
        {
            const string sql = @"UPDATE utilizador
                SET nome=@nome, email=@email, senha=@senha
                WHERE id=@id";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@nome", u.Nome);
                cmd.Parameters.AddWithValue("@email", u.Email);
                cmd.Parameters.AddWithValue("@senha", u.Senha);
                cmd.Parameters.AddWithValue("@id", u.Id);

                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Elimina um utilizador pelo seu ID.
        /// </summary>
        public void Eliminar(int id)
        {
            const string sql = "DELETE FROM utilizador WHERE id=@id";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // ── Leitura ────────────────────────────────────────────────

        /// <summary>
        /// Devolve o utilizador com o ID indicado, ou null se não existir.
        /// </summary>
        public Utilizador ObterPorId(int id)
        {
            const string sql = "SELECT * FROM utilizador WHERE id=@id";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Mapear(reader);
                }
            }
            return null;
        }

        /// <summary>
        /// Devolve o utilizador cujo email corresponde ao indicado,
        /// útil para autenticação.
        /// </summary>
        public Utilizador ObterPorEmail(string email)
        {
            const string sql = "SELECT * FROM utilizador WHERE email=@email";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@email", email);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Mapear(reader);
                }
            }
            return null;
        }

        /// <summary>
        /// Verifica se existe um utilizador com o email e senha fornecidos.
        /// Devolve o utilizador em caso de sucesso, null caso contrário.
        /// </summary>
        public Utilizador Autenticar(string email, string senha)
        {
            const string sql =
                "SELECT * FROM utilizador WHERE email=@email AND senha=@senha";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@senha", senha);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return Mapear(reader);
                }
            }
            return null;
        }

        /// <summary>
        /// Lista todos os utilizadores ordenados por nome.
        /// </summary>
        public List<Utilizador> ListarTodos()
        {
            var lista = new List<Utilizador>();
            const string sql = "SELECT * FROM utilizador ORDER BY nome";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                    while (reader.Read())
                        lista.Add(Mapear(reader));
            }
            return lista;
        }

        // ── Mapeamento ─────────────────────────────────────────────

        private Utilizador Mapear(MySqlDataReader reader)
            => new Utilizador
            {
                Id = reader.GetInt32("id"),
                Nome = reader.GetString("nome"),
                Email = reader.GetString("email"),
                Senha = reader.GetString("senha")
            };
    }
}