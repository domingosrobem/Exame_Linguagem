using System;

namespace SistemaSeguros.Models
{
    public enum TipoCoberturaAuto
    {
        ResponsabilidadeCivil,
        TerceirosAlargada,
        TodosOsRiscos
    }

    /// <summary>
    /// Apólice de seguro automóvel. HERDA de Apolice (abstracta).
    /// </summary>
    public class ApoliceAutomovel : Apolice
    {
        public string Matricula { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int AnoVeiculo { get; set; }
        public TipoCoberturaAuto TipoCobertura { get; set; }

        public override string TipoApolice => "Automóvel";

        public ApoliceAutomovel() : base() { }

        public ApoliceAutomovel(string numeroApolice, int idSegurado, DateTime dataInicio,
                                 DateTime dataFim, decimal premioMensal, decimal valorCobertura,
                                 string matricula, string marca, string modelo, int anoVeiculo,
                                 TipoCoberturaAuto tipoCobertura)
            : base(numeroApolice, idSegurado, dataInicio, dataFim, premioMensal, valorCobertura)
        {
            Matricula = matricula;
            Marca = marca;
            Modelo = modelo;
            AnoVeiculo = anoVeiculo;
            TipoCobertura = tipoCobertura;
        }

        /// <summary>
        /// Prémio base depende do tipo de cobertura e da idade do veículo.
        /// </summary>
        public override decimal CalcularPremioBase()
        {
            decimal fatorCobertura = TipoCobertura switch
            {
                TipoCoberturaAuto.ResponsabilidadeCivil => 1.0m,
                TipoCoberturaAuto.TerceirosAlargada => 1.5m,
                TipoCoberturaAuto.TodosOsRiscos => 2.2m,
                _ => 1.0m
            };

            int idadeVeiculo = DateTime.Now.Year - AnoVeiculo;
            decimal fatorIdade = idadeVeiculo > 10 ? 1.3m : (idadeVeiculo > 5 ? 1.15m : 1.0m);

            decimal premioBase = 25.00m * fatorCobertura * fatorIdade;
            return Math.Round(premioBase, 2);
        }
    }
}
