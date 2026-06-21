using System;

namespace SistemaSeguros.Models
{
    public enum PlanoSaude
    {
        Basico,
        Standard,
        Premium
    }

    /// <summary>
    /// Apólice de seguro de saúde. HERDA de Apolice (abstracta).
    /// </summary>
    public class ApoliceSaude : Apolice
    {
        public PlanoSaude Plano { get; set; }
        public int NumBeneficiarios { get; set; }
        public bool TemCoberturaDentaria { get; set; }

        public override string TipoApolice => "Saúde";

        public ApoliceSaude() : base() { }

        public ApoliceSaude(string numeroApolice, int idSegurado, DateTime dataInicio,
                             DateTime dataFim, decimal premioMensal, decimal valorCobertura,
                             PlanoSaude plano, int numBeneficiarios, bool temCoberturaDentaria)
            : base(numeroApolice, idSegurado, dataInicio, dataFim, premioMensal, valorCobertura)
        {
            Plano = plano;
            NumBeneficiarios = numBeneficiarios;
            TemCoberturaDentaria = temCoberturaDentaria;
        }

        /// <summary>
        /// Prémio base depende do plano, número de beneficiários e cobertura dentária.
        /// </summary>
        public override decimal CalcularPremioBase()
        {
            decimal valorPlano = Plano switch
            {
                PlanoSaude.Basico => 15.00m,
                PlanoSaude.Standard => 28.00m,
                PlanoSaude.Premium => 45.00m,
                _ => 15.00m
            };

            decimal premioBase = valorPlano * NumBeneficiarios;
            if (TemCoberturaDentaria)
                premioBase += 8.00m * NumBeneficiarios;

            return Math.Round(premioBase, 2);
        }
    }
}
