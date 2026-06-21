using System;

namespace SistemaSeguros.Models
{
    public enum EstadoIndemnizacao
    {
        Pendente,
        Paga,
        Recusada
    }

    /// <summary>
    /// Representa a indemnização paga (ou a pagar) referente a um sinistro.
    /// COMPOSIÇÃO: parte integrante do Sinistro — não existe isoladamente.
    /// </summary>
    public class Indemnizacao
    {
        public int IdIndemnizacao { get; set; }
        public int IdSinistro { get; set; }
        public decimal ValorCalculado { get; set; }
        public decimal ValorPago { get; set; }
        public DateTime DataCalculo { get; set; }
        public DateTime? DataPagamento { get; set; }
        public EstadoIndemnizacao Estado { get; set; }
        public string Observacoes { get; set; }

        public Indemnizacao()
        {
            DataCalculo = DateTime.Now;
            Estado = EstadoIndemnizacao.Pendente;
        }

        public void RegistarPagamento(decimal valorPago)
        {
            ValorPago = valorPago;
            DataPagamento = DateTime.Now;
            Estado = EstadoIndemnizacao.Paga;
        }

        public void Recusar(string motivo)
        {
            Estado = EstadoIndemnizacao.Recusada;
            Observacoes = motivo;
        }

        public override string ToString() =>
            $"Indemnização: {ValorCalculado:N2} AOA - {Estado}";
    }
}
