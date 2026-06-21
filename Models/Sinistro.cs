using System;

namespace SistemaSeguros.Models
{
    public enum EstadoSinistro
    {
        Registado,
        EmAnalise,
        Aprovado,
        Rejeitado,
        Encerrado
    }

    /// <summary>
    /// Representa um sinistro participado pelo segurado.
    /// ASSOCIAÇÃO: Sinistro associa-se a Apolice (N sinistros para 1 apólice).
    /// COMPOSIÇÃO: Sinistro compõe Indemnizacao — a Indemnizacao não tem
    /// existência própria fora do Sinistro a que pertence (se o sinistro
    /// for eliminado, a indemnização morre com ele).
    /// </summary>
    public class Sinistro
    {
        public int IdSinistro { get; set; }
        public string NumeroSinistro { get; set; }

        // Associação N..1 com Apolice (guarda apenas a chave + referência opcional)
        public int IdApolice { get; set; }
        public Apolice ApoliceAssociada { get; set; }

        public DateTime DataOcorrencia { get; set; }
        public DateTime DataRegisto { get; set; }
        public string Descricao { get; set; }
        public decimal ValorReclamado { get; set; }
        public EstadoSinistro Estado { get; set; }

        // Composição: a indemnização "vive dentro" do sinistro
        public Indemnizacao Indemnizacao { get; private set; }

        public Sinistro()
        {
            DataRegisto = DateTime.Now;
            Estado = EstadoSinistro.Registado;
        }

        public Sinistro(string numeroSinistro, int idApolice, DateTime dataOcorrencia,
                         string descricao, decimal valorReclamado)
        {
            NumeroSinistro = numeroSinistro;
            IdApolice = idApolice;
            DataOcorrencia = dataOcorrencia;
            Descricao = descricao;
            ValorReclamado = valorReclamado;
            DataRegisto = DateTime.Now;
            Estado = EstadoSinistro.Registado;
        }

        /// <summary>
        /// Cria (compõe) a indemnização associada a este sinistro, aplicando
        /// o limite de cobertura definido na apólice associada.
        /// </summary>
        public Indemnizacao CalcularIndemnizacao(decimal percentagemFranquia = 0m)
        {
            if (ApoliceAssociada == null)
                throw new InvalidOperationException("A apólice associada ao sinistro não foi carregada.");

            decimal valorFranquia = ValorReclamado * percentagemFranquia;
            decimal valorAposFranquia = ValorReclamado - valorFranquia;

            bool dentroDoLimite = ApoliceAssociada.VerificarLimiteCobertura(valorAposFranquia);

            decimal valorFinal = dentroDoLimite
                ? valorAposFranquia
                : ApoliceAssociada.ValorCobertura; // limitado ao tecto da apólice

            var indemnizacao = new Indemnizacao
            {
                IdSinistro = this.IdSinistro,
                ValorCalculado = Math.Round(valorFinal, 2),
                DataCalculo = DateTime.Now,
                Estado = EstadoIndemnizacao.Pendente,
                Observacoes = dentroDoLimite
                    ? "Valor dentro do limite de cobertura."
                    : "Valor reduzido ao limite máximo de cobertura da apólice."
            };

            Indemnizacao = indemnizacao;
            Estado = EstadoSinistro.EmAnalise;

            return indemnizacao;
        }

        public override string ToString() =>
            $"{NumeroSinistro} - {DataOcorrencia:dd/MM/yyyy} - {ValorReclamado:N2} AOA - {Estado}";
    }
}
