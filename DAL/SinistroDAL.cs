using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaSeguros.Models;

namespace SistemaSeguros.DAL
{
    public class SinistroDAL
    {
        public int Registar(Sinistro s)
        {
            const string sql = @"INSERT INTO sinistro
                (numero_sinistro, id_apolice, data_ocorrencia, descricao, valor_reclamado, estado)
                VALUES (@numero, @idApolice, @dataOcorrencia, @descricao, @valorReclamado, @estado);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@numero", s.NumeroSinistro);
                cmd.Parameters.AddWithValue("@idApolice", s.IdApolice);
                cmd.Parameters.AddWithValue("@dataOcorrencia", s.DataOcorrencia);
                cmd.Parameters.AddWithValue("@descricao", s.Descricao);
                cmd.Parameters.AddWithValue("@valorReclamado", s.ValorReclamado);
                cmd.Parameters.AddWithValue("@estado", s.Estado.ToString().ToUpper());

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void AtualizarEstado(int idSinistro, EstadoSinistro novoEstado)
        {
            const string sql = "UPDATE sinistro SET estado=@estado WHERE id_sinistro=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@estado", novoEstado.ToString().ToUpper());
                cmd.Parameters.AddWithValue("@id", idSinistro);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Sinistro ObterPorId(int idSinistro)
        {
            const string sql = "SELECT * FROM sinistro WHERE id_sinistro=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSinistro);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapearSinistro(reader);
                }
            }
            return null;
        }

        public List<Sinistro> ListarPorApolice(int idApolice)
        {
            var lista = new List<Sinistro>();
            const string sql = "SELECT * FROM sinistro WHERE id_apolice=@id ORDER BY data_ocorrencia DESC";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idApolice);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearSinistro(reader));
                }
            }
            return lista;
        }

        public List<Sinistro> ListarTodos()
        {
            var lista = new List<Sinistro>();
            const string sql = "SELECT * FROM sinistro ORDER BY data_registo DESC";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearSinistro(reader));
                }
            }
            return lista;
        }

        /// <summary>
        /// Dados agregados para o relatório de sinistros (usa a view vw_relatorio_sinistros).
        /// </summary>
        public List<Dictionary<string, object>> ObterRelatorio(DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var resultado = new List<Dictionary<string, object>>();
            string sql = "SELECT * FROM vw_relatorio_sinistros WHERE 1=1";

            if (dataInicio.HasValue) sql += " AND data_ocorrencia >= @inicio";
            if (dataFim.HasValue) sql += " AND data_ocorrencia <= @fim";
            sql += " ORDER BY data_ocorrencia DESC";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                if (dataInicio.HasValue) cmd.Parameters.AddWithValue("@inicio", dataInicio.Value);
                if (dataFim.HasValue) cmd.Parameters.AddWithValue("@fim", dataFim.Value);

                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var linha = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                            linha[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                        resultado.Add(linha);
                    }
                }
            }
            return resultado;
        }

        private Sinistro MapearSinistro(MySqlDataReader reader)
        {
            return new Sinistro
            {
                IdSinistro = reader.GetInt32("id_sinistro"),
                NumeroSinistro = reader.GetString("numero_sinistro"),
                IdApolice = reader.GetInt32("id_apolice"),
                DataOcorrencia = reader.GetDateTime("data_ocorrencia"),
                DataRegisto = reader.GetDateTime("data_registo"),
                Descricao = reader.GetString("descricao"),
                ValorReclamado = reader.GetDecimal("valor_reclamado"),
                Estado = (EstadoSinistro)Enum.Parse(typeof(EstadoSinistro),
                    reader.GetString("estado").Replace("_", ""), true)
            };
        }
    }
}
