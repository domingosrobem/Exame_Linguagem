using System;
using MySql.Data.MySqlClient;
using SistemaSeguros.Models;

namespace SistemaSeguros.DAL
{
    public class IndemnizacaoDAL
    {
        public int Inserir(Indemnizacao i)
        {
            const string sql = @"INSERT INTO indemnizacao
                (id_sinistro, valor_calculado, valor_pago, estado, observacoes)
                VALUES (@idSinistro, @valorCalculado, @valorPago, @estado, @observacoes);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@idSinistro", i.IdSinistro);
                cmd.Parameters.AddWithValue("@valorCalculado", i.ValorCalculado);
                cmd.Parameters.AddWithValue("@valorPago", i.ValorPago);
                cmd.Parameters.AddWithValue("@estado", i.Estado.ToString().ToUpper());
                cmd.Parameters.AddWithValue("@observacoes", (object)i.Observacoes ?? DBNull.Value);

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void RegistarPagamento(int idIndemnizacao, decimal valorPago)
        {
            const string sql = @"UPDATE indemnizacao
                                  SET valor_pago=@valorPago, data_pagamento=NOW(), estado='PAGA'
                                  WHERE id_indemnizacao=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@valorPago", valorPago);
                cmd.Parameters.AddWithValue("@id", idIndemnizacao);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public Indemnizacao ObterPorSinistro(int idSinistro)
        {
            const string sql = "SELECT * FROM indemnizacao WHERE id_sinistro=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSinistro);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Indemnizacao
                        {
                            IdIndemnizacao = reader.GetInt32("id_indemnizacao"),
                            IdSinistro = reader.GetInt32("id_sinistro"),
                            ValorCalculado = reader.GetDecimal("valor_calculado"),
                            ValorPago = reader.GetDecimal("valor_pago"),
                            DataCalculo = reader.GetDateTime("data_calculo"),
                            DataPagamento = reader.IsDBNull(reader.GetOrdinal("data_pagamento"))
                                ? (DateTime?)null
                                : reader.GetDateTime("data_pagamento"),
                            Estado = (EstadoIndemnizacao)Enum.Parse(typeof(EstadoIndemnizacao),
                                reader.GetString("estado"), true),
                            Observacoes = reader.IsDBNull(reader.GetOrdinal("observacoes"))
                                ? null : reader.GetString("observacoes")
                        };
                    }
                }
            }
            return null;
        }
    }
}
