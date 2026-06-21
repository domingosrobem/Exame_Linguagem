using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaSeguros.Models;

namespace SistemaSeguros.DAL
{

    public class ApoliceDAL
    {
        public int EmitirApoliceAutomovel(ApoliceAutomovel a)
        {
            const string sql = @"INSERT INTO apolice
                (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal,
                 valor_cobertura, estado, matricula, marca, modelo, ano_veiculo, tipo_cobertura_auto)
                VALUES
                (@numero, 'AUTOMOVEL', @idSegurado, @inicio, @fim, @premio, @cobertura, @estado,
                 @matricula, @marca, @modelo, @ano, @tipoCobertura);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                AdicionarParametrosComuns(cmd, a);
                cmd.Parameters.AddWithValue("@matricula", a.Matricula);
                cmd.Parameters.AddWithValue("@marca", a.Marca);
                cmd.Parameters.AddWithValue("@modelo", a.Modelo);
                cmd.Parameters.AddWithValue("@ano", a.AnoVeiculo);
                cmd.Parameters.AddWithValue("@tipoCobertura", a.TipoCobertura.ToString().ToUpper());

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int EmitirApoliceHabitacao(ApoliceHabitacao a)
        {
            const string sql = @"INSERT INTO apolice
                (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal,
                 valor_cobertura, estado, morada_imovel, tipo_imovel, area_m2, valor_imovel)
                VALUES
                (@numero, 'HABITACAO', @idSegurado, @inicio, @fim, @premio, @cobertura, @estado,
                 @moradaImovel, @tipoImovel, @area, @valorImovel);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                AdicionarParametrosComuns(cmd, a);
                cmd.Parameters.AddWithValue("@moradaImovel", a.MoradaImovel);
                cmd.Parameters.AddWithValue("@tipoImovel", a.TipoImovel.ToString().ToUpper());
                cmd.Parameters.AddWithValue("@area", a.AreaM2);
                cmd.Parameters.AddWithValue("@valorImovel", a.ValorImovel);

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int EmitirApoliceSaude(ApoliceSaude a)
        {
            const string sql = @"INSERT INTO apolice
                (numero_apolice, tipo_apolice, id_segurado, data_inicio, data_fim, premio_mensal,
                 valor_cobertura, estado, plano_saude, num_beneficiarios, tem_cobertura_dentaria)
                VALUES
                (@numero, 'SAUDE', @idSegurado, @inicio, @fim, @premio, @cobertura, @estado,
                 @plano, @numBeneficiarios, @temDentaria);
                SELECT LAST_INSERT_ID();";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                AdicionarParametrosComuns(cmd, a);
                cmd.Parameters.AddWithValue("@plano", a.Plano.ToString().ToUpper());
                cmd.Parameters.AddWithValue("@numBeneficiarios", a.NumBeneficiarios);
                cmd.Parameters.AddWithValue("@temDentaria", a.TemCoberturaDentaria);

                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void AdicionarParametrosComuns(MySqlCommand cmd, Apolice a)
        {
            cmd.Parameters.AddWithValue("@numero", a.NumeroApolice);
            cmd.Parameters.AddWithValue("@idSegurado", a.IdSegurado);
            cmd.Parameters.AddWithValue("@inicio", a.DataInicio);
            cmd.Parameters.AddWithValue("@fim", a.DataFim);
            cmd.Parameters.AddWithValue("@premio", a.PremioMensal);
            cmd.Parameters.AddWithValue("@cobertura", a.ValorCobertura);
            cmd.Parameters.AddWithValue("@estado", a.Estado.ToString().ToUpper());
        }

        
        public void AtualizarApolice(Apolice a)
        {
            const string sql = @"UPDATE apolice SET
                data_inicio=@inicio, data_fim=@fim, premio_mensal=@premio,
                valor_cobertura=@cobertura, estado=@estado
                WHERE id_apolice=@id";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@inicio", a.DataInicio);
                cmd.Parameters.AddWithValue("@fim", a.DataFim);
                cmd.Parameters.AddWithValue("@premio", a.PremioMensal);
                cmd.Parameters.AddWithValue("@cobertura", a.ValorCobertura);
                cmd.Parameters.AddWithValue("@estado", a.Estado.ToString().ToUpper());
                cmd.Parameters.AddWithValue("@id", a.IdApolice);

                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

        
        public void AtualizarApoliceCompleta(Apolice a)
        {
            string sql;
            switch (a)
            {
                case ApoliceAutomovel auto:
                    sql = @"UPDATE apolice SET
                        data_inicio=@inicio, data_fim=@fim, premio_mensal=@premio,
                        valor_cobertura=@cobertura, estado=@estado,
                        matricula=@matricula, marca=@marca, modelo=@modelo,
                        ano_veiculo=@ano, tipo_cobertura_auto=@tipoCobertura
                        WHERE id_apolice=@id";
                    using (var conexao = ConexaoBD.ObterConexao())
                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        AdicionarParametrosAtualizacaoComuns(cmd, auto);
                        cmd.Parameters.AddWithValue("@matricula", auto.Matricula);
                        cmd.Parameters.AddWithValue("@marca", auto.Marca);
                        cmd.Parameters.AddWithValue("@modelo", auto.Modelo);
                        cmd.Parameters.AddWithValue("@ano", auto.AnoVeiculo);
                        cmd.Parameters.AddWithValue("@tipoCobertura", auto.TipoCobertura.ToString().ToUpper());
                        conexao.Open();
                        cmd.ExecuteNonQuery();
                    }
                    break;

                case ApoliceHabitacao hab:
                    sql = @"UPDATE apolice SET
                        data_inicio=@inicio, data_fim=@fim, premio_mensal=@premio,
                        valor_cobertura=@cobertura, estado=@estado,
                        morada_imovel=@moradaImovel, tipo_imovel=@tipoImovel,
                        area_m2=@area, valor_imovel=@valorImovel
                        WHERE id_apolice=@id";
                    using (var conexao = ConexaoBD.ObterConexao())
                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        AdicionarParametrosAtualizacaoComuns(cmd, hab);
                        cmd.Parameters.AddWithValue("@moradaImovel", hab.MoradaImovel);
                        cmd.Parameters.AddWithValue("@tipoImovel", hab.TipoImovel.ToString().ToUpper());
                        cmd.Parameters.AddWithValue("@area", hab.AreaM2);
                        cmd.Parameters.AddWithValue("@valorImovel", hab.ValorImovel);
                        conexao.Open();
                        cmd.ExecuteNonQuery();
                    }
                    break;

                case ApoliceSaude sau:
                    sql = @"UPDATE apolice SET
                        data_inicio=@inicio, data_fim=@fim, premio_mensal=@premio,
                        valor_cobertura=@cobertura, estado=@estado,
                        plano_saude=@plano, num_beneficiarios=@numBeneficiarios,
                        tem_cobertura_dentaria=@temDentaria
                        WHERE id_apolice=@id";
                    using (var conexao = ConexaoBD.ObterConexao())
                    using (var cmd = new MySqlCommand(sql, conexao))
                    {
                        AdicionarParametrosAtualizacaoComuns(cmd, sau);
                        cmd.Parameters.AddWithValue("@plano", sau.Plano.ToString().ToUpper());
                        cmd.Parameters.AddWithValue("@numBeneficiarios", sau.NumBeneficiarios);
                        cmd.Parameters.AddWithValue("@temDentaria", sau.TemCoberturaDentaria);
                        conexao.Open();
                        cmd.ExecuteNonQuery();
                    }
                    break;

                default:
                    throw new InvalidOperationException("Tipo de apólice desconhecido para actualização.");
            }
        }

        private void AdicionarParametrosAtualizacaoComuns(MySqlCommand cmd, Apolice a)
        {
            cmd.Parameters.AddWithValue("@inicio", a.DataInicio);
            cmd.Parameters.AddWithValue("@fim", a.DataFim);
            cmd.Parameters.AddWithValue("@premio", a.PremioMensal);
            cmd.Parameters.AddWithValue("@cobertura", a.ValorCobertura);
            cmd.Parameters.AddWithValue("@estado", a.Estado.ToString().ToUpper());
            cmd.Parameters.AddWithValue("@id", a.IdApolice);
        }

        
        public int ContarSinistros(int idApolice)
        {
            const string sql = "SELECT COUNT(*) FROM sinistro WHERE id_apolice=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idApolice);
                conexao.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void EliminarApolice(int idApolice)
        {
            const string sql = "DELETE FROM apolice WHERE id_apolice=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idApolice);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

      
        public void CancelarApolice(int idApolice)
        {
            const string sql = "UPDATE apolice SET estado='CANCELADA' WHERE id_apolice=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idApolice);
                conexao.Open();
                cmd.ExecuteNonQuery();
            }
        }

      

        public Apolice ObterPorId(int idApolice)
        {
            const string sql = "SELECT * FROM apolice WHERE id_apolice=@id";
            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idApolice);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                        return MapearApolice(reader);
                }
            }
            return null;
        }

        public List<Apolice> ListarTodas()
        {
            var lista = new List<Apolice>();
            const string sql = "SELECT * FROM apolice ORDER BY id_apolice DESC";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearApolice(reader));
                }
            }
            return lista;
        }

        public List<Apolice> ListarPorSegurado(int idSegurado)
        {
            var lista = new List<Apolice>();
            const string sql = "SELECT * FROM apolice WHERE id_segurado=@id ORDER BY id_apolice DESC";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@id", idSegurado);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearApolice(reader));
                }
            }
            return lista;
        }

        /// <summary>
        /// Lista apólices cuja data de fim já passou ou está próxima
        /// (úteis para processar renovações).
        /// </summary>
        public List<Apolice> ListarParaRenovar(int diasAntecedencia = 30)
        {
            var lista = new List<Apolice>();
            const string sql = @"SELECT * FROM apolice
                                  WHERE estado = 'ATIVA'
                                  AND data_fim <= DATE_ADD(CURDATE(), INTERVAL @dias DAY)
                                  ORDER BY data_fim";

            using (var conexao = ConexaoBD.ObterConexao())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                cmd.Parameters.AddWithValue("@dias", diasAntecedencia);
                conexao.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lista.Add(MapearApolice(reader));
                }
            }
            return lista;
        }

        /// <summary>
        /// Mapeia a linha da BD para a subclasse concreta correta,
        /// de acordo com a coluna discriminadora 'tipo_apolice'.
        /// </summary>
        private Apolice MapearApolice(MySqlDataReader reader)
        {
            string tipo = reader.GetString("tipo_apolice");
            Apolice apolice;

            switch (tipo)
            {
                case "AUTOMOVEL":
                    apolice = new ApoliceAutomovel
                    {
                        Matricula = reader.GetString("matricula"),
                        Marca = reader.GetString("marca"),
                        Modelo = reader.GetString("modelo"),
                        AnoVeiculo = reader.GetInt32("ano_veiculo"),
                        TipoCobertura = ParseEnum<TipoCoberturaAuto>(reader.GetString("tipo_cobertura_auto"))
                    };
                    break;

                case "HABITACAO":
                    apolice = new ApoliceHabitacao
                    {
                        MoradaImovel = reader.GetString("morada_imovel"),
                        TipoImovel = ParseEnum<TipoImovel>(reader.GetString("tipo_imovel")),
                        AreaM2 = reader.GetDecimal("area_m2"),
                        ValorImovel = reader.GetDecimal("valor_imovel")
                    };
                    break;

                case "SAUDE":
                    apolice = new ApoliceSaude
                    {
                        Plano = ParseEnum<PlanoSaude>(reader.GetString("plano_saude")),
                        NumBeneficiarios = reader.GetInt32("num_beneficiarios"),
                        TemCoberturaDentaria = reader.GetBoolean("tem_cobertura_dentaria")
                    };
                    break;

                default:
                    throw new InvalidOperationException($"Tipo de apólice desconhecido: {tipo}");
            }

            apolice.IdApolice = reader.GetInt32("id_apolice");
            apolice.NumeroApolice = reader.GetString("numero_apolice");
            apolice.IdSegurado = reader.GetInt32("id_segurado");
            apolice.DataInicio = reader.GetDateTime("data_inicio");
            apolice.DataFim = reader.GetDateTime("data_fim");
            apolice.PremioMensal = reader.GetDecimal("premio_mensal");
            apolice.ValorCobertura = reader.GetDecimal("valor_cobertura");
            apolice.Estado = ParseEnum<EstadoApolice>(reader.GetString("estado"));

            return apolice;
        }

        private static T ParseEnum<T>(string valor) where T : struct
        {
            // Converte ex.: "TERCEIROS_ALARGADA" -> "TerceirosAlargada"
            string normalizado = string.Join("", valor.Split('_'))
                .ToLower();
            foreach (T item in Enum.GetValues(typeof(T)))
            {
                if (item.ToString().ToLower() == normalizado)
                    return item;
            }
            // fallback simples
            return (T)Enum.Parse(typeof(T), valor.Replace("_", ""), true);
        }
    }
}
