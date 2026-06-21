using System;

namespace SistemaSeguros.Models
{
    public enum EstadoApolice
    {
        Ativa,
        Expirada,
        Cancelada,
        Renovada
    }

    /// <summary>
    /// Classe ABSTRACTA que representa uma apólice de seguro genérica.
    /// ApoliceAutomovel, ApoliceHabitacao e ApoliceSaude HERDAM desta classe.
    /// Segurado AGREGA Apolice (1..*) — a apólice pode existir/ser referenciada
    /// fora do segurado (agregação, não composição).
    /// Sinistro associa-se a Apolice (N sinistros para 1 apólice).
    /// </summary>
    public abstract class Apolice
    {
        public int IdApolice { get; set; }
        public string NumeroApolice { get; set; }
        public int IdSegurado { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public decimal PremioMensal { get; set; }
        public decimal ValorCobertura { get; set; }   // limite máximo de cobertura
        public EstadoApolice Estado { get; set; }

        protected Apolice()
        {
            Estado = EstadoApolice.Ativa;
        }

        protected Apolice(string numeroApolice, int idSegurado, DateTime dataInicio,
                           DateTime dataFim, decimal premioMensal, decimal valorCobertura)
        {
            NumeroApolice = numeroApolice;
            IdSegurado = idSegurado;
            DataInicio = dataInicio;
            DataFim = dataFim;
            PremioMensal = premioMensal;
            ValorCobertura = valorCobertura;
            Estado = EstadoApolice.Ativa;
        }

        /// <summary>
        /// Devolve a designação concreta do tipo de apólice.
        /// Implementado de forma diferente em cada subclasse (polimorfismo).
        /// </summary>
        public abstract string TipoApolice { get; }

        /// <summary>
        /// Cada subtipo de apólice calcula o prémio base de forma diferente,
        /// de acordo com as suas regras de negócio específicas.
        /// </summary>
        public abstract decimal CalcularPremioBase();

        /// <summary>
        /// Verifica se um determinado valor de indemnização ainda respeita
        /// o limite de cobertura contratado nesta apólice.
        /// </summary>
        public virtual bool VerificarLimiteCobertura(decimal valorIndemnizacao)
        {
            return valorIndemnizacao <= ValorCobertura;
        }

        /// <summary>
        /// Verifica se a apólice se encontra dentro do período de vigência.
        /// </summary>
        public bool EstaVigente(DateTime dataReferencia)
        {
            return Estado == EstadoApolice.Ativa
                   && dataReferencia >= DataInicio
                   && dataReferencia <= DataFim;
        }

        /// <summary>
        /// Processa a renovação da apólice por mais um período (em meses),
        /// actualizando datas e devolvendo a nova data de fim.
        /// </summary>
        public virtual DateTime ProcessarRenovacao(int mesesRenovacao = 12)
        {
            DateTime novaDataInicio = DataFim;
            DateTime novaDataFim = DataFim.AddMonths(mesesRenovacao);

            DataInicio = novaDataInicio;
            DataFim = novaDataFim;
            Estado = EstadoApolice.Renovada;

            return novaDataFim;
        }

        public override string ToString()
        {
            return $"{NumeroApolice} [{TipoApolice}] - Cobertura: {ValorCobertura:N2} AOA - Estado: {Estado}";
        }
    }
}
