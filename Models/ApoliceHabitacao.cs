using System;

namespace SistemaSeguros.Models
{
    public enum TipoImovel
    {
        Apartamento,
        Moradia,
        Outro
    }

    /// <summary>
    /// Apólice de seguro de habitação. HERDA de Apolice (abstracta).
    /// </summary>
    public class ApoliceHabitacao : Apolice
    {
        public string MoradaImovel { get; set; }
        public TipoImovel TipoImovel { get; set; }
        public decimal AreaM2 { get; set; }
        public decimal ValorImovel { get; set; }

        public override string TipoApolice => "Habitação";

        public ApoliceHabitacao() : base() { }

        public ApoliceHabitacao(string numeroApolice, int idSegurado, DateTime dataInicio,
                                 DateTime dataFim, decimal premioMensal, decimal valorCobertura,
                                 string moradaImovel, TipoImovel tipoImovel, decimal areaM2,
                                 decimal valorImovel)
            : base(numeroApolice, idSegurado, dataInicio, dataFim, premioMensal, valorCobertura)
        {
            MoradaImovel = moradaImovel;
            TipoImovel = tipoImovel;
            AreaM2 = areaM2;
            ValorImovel = valorImovel;
        }

        /// <summary>
        /// Prémio base proporcional ao valor do imóvel e ao tipo.
        /// </summary>
        public override decimal CalcularPremioBase()
        {
            decimal fatorTipo = TipoImovel switch
            {
                TipoImovel.Apartamento => 0.0035m,
                TipoImovel.Moradia => 0.0045m,
                TipoImovel.Outro => 0.0040m,
                _ => 0.0035m
            };

            decimal premioBase = ValorImovel * fatorTipo;
            return Math.Round(premioBase, 2);
        }
    }
}
