using System;
using System.Collections.Generic;
using System.Linq;
using SistemaSeguros.DAL;
using SistemaSeguros.Models;

namespace SistemaSeguros.Negocio
{
    /// <summary>
    /// Classe central do sistema. Coordena as operações de negócio:
    /// emissão de apólices, registo de sinistros, cálculo de indemnizações,
    /// verificação de limites de cobertura, renovação de apólices e
    /// geração de relatórios de sinistros.
    /// </summary>
    public class GestorSeguros
    {
        private readonly SeguradoDAL _seguradoDAL = new SeguradoDAL();
        private readonly ApoliceDAL _apoliceDAL = new ApoliceDAL();
        private readonly SinistroDAL _sinistroDAL = new SinistroDAL();
        private readonly IndemnizacaoDAL _indemnizacaoDAL = new IndemnizacaoDAL();

        // ===================================================================
        // GESTÃO DE SEGURADOS
        // ===================================================================

        public int RegistarSegurado(Segurado segurado)
        {
            if (string.IsNullOrWhiteSpace(segurado.Nome))
                throw new ArgumentException("O nome do segurado é obrigatório.");
            if (string.IsNullOrWhiteSpace(segurado.Nif))
                throw new ArgumentException("O NIF do segurado é obrigatório.");

            return _seguradoDAL.Inserir(segurado);
        }

        public List<Segurado> ListarSegurados() => _seguradoDAL.ListarTodos();

        public Segurado ObterSegurado(int idSegurado) => _seguradoDAL.ObterPorId(idSegurado);

        /// <summary>Actualiza os dados de um segurado já existente.</summary>
        public void AtualizarSegurado(Segurado segurado)
        {
            if (segurado.IdSegurado <= 0)
                throw new ArgumentException("Segurado inválido para actualização.");
            if (string.IsNullOrWhiteSpace(segurado.Nome))
                throw new ArgumentException("O nome do segurado é obrigatório.");
            if (string.IsNullOrWhiteSpace(segurado.Nif))
                throw new ArgumentException("O NIF do segurado é obrigatório.");

            _seguradoDAL.Atualizar(segurado);
        }

        /// <summary>
        /// Elimina um segurado, desde que não possua apólices associadas
        /// (protege a integridade da agregação Segurado 1..* Apolice).
        /// </summary>
        public void RemoverSegurado(int idSegurado)
        {
            int totalApolices = _seguradoDAL.ContarApolices(idSegurado);
            if (totalApolices > 0)
                throw new InvalidOperationException(
                    $"Não é possível eliminar este segurado: possui {totalApolices} apólice(s) associada(s). " +
                    "Elimine ou transfira as apólices primeiro.");

            _seguradoDAL.Remover(idSegurado);
        }

        // ===================================================================
        // EMISSÃO DE APÓLICES (um método por tipo concreto)
        // ===================================================================

        public int EmitirApoliceAutomovel(ApoliceAutomovel apolice)
        {
            ValidarDadosApoliceComuns(apolice);
            if (string.IsNullOrWhiteSpace(apolice.Matricula))
                throw new ArgumentException("A matrícula é obrigatória para apólices de automóvel.");

            // Se o prémio não tiver sido definido manualmente, usa o cálculo automático
            if (apolice.PremioMensal <= 0)
                apolice.PremioMensal = apolice.CalcularPremioBase();

            return _apoliceDAL.EmitirApoliceAutomovel(apolice);
        }

        public int EmitirApoliceHabitacao(ApoliceHabitacao apolice)
        {
            ValidarDadosApoliceComuns(apolice);
            if (apolice.ValorImovel <= 0)
                throw new ArgumentException("O valor do imóvel deve ser superior a zero.");

            if (apolice.PremioMensal <= 0)
                apolice.PremioMensal = apolice.CalcularPremioBase();

            return _apoliceDAL.EmitirApoliceHabitacao(apolice);
        }

        public int EmitirApoliceSaude(ApoliceSaude apolice)
        {
            ValidarDadosApoliceComuns(apolice);
            if (apolice.NumBeneficiarios <= 0)
                throw new ArgumentException("O número de beneficiários deve ser superior a zero.");

            if (apolice.PremioMensal <= 0)
                apolice.PremioMensal = apolice.CalcularPremioBase();

            return _apoliceDAL.EmitirApoliceSaude(apolice);
        }

        private void ValidarDadosApoliceComuns(Apolice apolice)
        {
            if (apolice.IdSegurado <= 0)
                throw new ArgumentException("É necessário indicar um segurado válido.");
            if (apolice.DataFim <= apolice.DataInicio)
                throw new ArgumentException("A data de fim deve ser posterior à data de início.");
            if (apolice.ValorCobertura <= 0)
                throw new ArgumentException("O valor de cobertura deve ser superior a zero.");
            if (string.IsNullOrWhiteSpace(apolice.NumeroApolice))
                apolice.NumeroApolice = GerarNumeroApolice(apolice.TipoApolice);
        }

        /// <summary>Gera um número de apólice único com base no tipo e timestamp.</summary>
        private string GerarNumeroApolice(string tipo)
        {
            string prefixo = tipo switch
            {
                "Automóvel" => "AUTO",
                "Habitação" => "HAB",
                "Saúde" => "SAU",
                _ => "APL"
            };
            return $"{prefixo}-{DateTime.Now:yyyyMMddHHmmss}";
        }

        public List<Apolice> ListarApolices() => _apoliceDAL.ListarTodas();

        public List<Apolice> ListarApolicesPorSegurado(int idSegurado) =>
            _apoliceDAL.ListarPorSegurado(idSegurado);

        public Apolice ObterApolice(int idApolice) => _apoliceDAL.ObterPorId(idApolice);

        /// <summary>
        /// Actualiza uma apólice existente (campos comuns + específicos do
        /// subtipo concreto), reaplicando as mesmas validações da emissão.
        /// </summary>
        public void AtualizarApolice(Apolice apolice)
        {
            if (apolice.IdApolice <= 0)
                throw new ArgumentException("Apólice inválida para actualização.");

            ValidarDadosApoliceComuns(apolice);

            switch (apolice)
            {
                case ApoliceAutomovel auto when string.IsNullOrWhiteSpace(auto.Matricula):
                    throw new ArgumentException("A matrícula é obrigatória para apólices de automóvel.");
                case ApoliceHabitacao hab when hab.ValorImovel <= 0:
                    throw new ArgumentException("O valor do imóvel deve ser superior a zero.");
                case ApoliceSaude sau when sau.NumBeneficiarios <= 0:
                    throw new ArgumentException("O número de beneficiários deve ser superior a zero.");
            }

            _apoliceDAL.AtualizarApoliceCompleta(apolice);
        }

        /// <summary>
        /// Elimina definitivamente uma apólice, desde que não tenha sinistros
        /// associados (protege a integridade da associação Sinistro N..1 Apolice).
        /// Para apólices com histórico, usar CancelarApolice (soft-delete).
        /// </summary>
        public void RemoverApolice(int idApolice)
        {
            int totalSinistros = _apoliceDAL.ContarSinistros(idApolice);
            if (totalSinistros > 0)
                throw new InvalidOperationException(
                    $"Não é possível eliminar esta apólice: possui {totalSinistros} sinistro(s) associado(s). " +
                    "Pode cancelá-la em alternativa.");

            _apoliceDAL.EliminarApolice(idApolice);
        }

        /// <summary>Cancela uma apólice (soft-delete) sem a remover fisicamente da base de dados.</summary>
        public void CancelarApolice(int idApolice)
        {
            _apoliceDAL.CancelarApolice(idApolice);
        }

        // ===================================================================
        // REGISTO DE SINISTROS
        // ===================================================================

        public int RegistarSinistro(Sinistro sinistro)
        {
            var apolice = _apoliceDAL.ObterPorId(sinistro.IdApolice);
            if (apolice == null)
                throw new InvalidOperationException("A apólice indicada não existe.");

            if (!apolice.EstaVigente(sinistro.DataOcorrencia))
                throw new InvalidOperationException(
                    "A apólice não estava vigente na data de ocorrência do sinistro.");

            if (string.IsNullOrWhiteSpace(sinistro.NumeroSinistro))
                sinistro.NumeroSinistro = $"SIN-{DateTime.Now:yyyyMMddHHmmss}";

            return _sinistroDAL.Registar(sinistro);
        }

        public List<Sinistro> ListarSinistrosPorApolice(int idApolice) =>
            _sinistroDAL.ListarPorApolice(idApolice);

        public List<Sinistro> ListarTodosSinistros() => _sinistroDAL.ListarTodos();

        // ===================================================================
        // CÁLCULO DE INDEMNIZAÇÃO E VERIFICAÇÃO DE LIMITE DE COBERTURA
        // ===================================================================

        /// <summary>
        /// Calcula a indemnização de um sinistro, respeitando sempre o limite
        /// de cobertura da respectiva apólice, e persiste o resultado.
        /// </summary>
        public Indemnizacao CalcularEPersistirIndemnizacao(int idSinistro, decimal percentagemFranquia = 0m)
        {
            var sinistro = _sinistroDAL.ObterPorId(idSinistro);
            if (sinistro == null)
                throw new InvalidOperationException("Sinistro não encontrado.");

            var apolice = _apoliceDAL.ObterPorId(sinistro.IdApolice);
            if (apolice == null)
                throw new InvalidOperationException("A apólice associada ao sinistro não foi encontrada.");

            sinistro.ApoliceAssociada = apolice;

            var indemnizacao = sinistro.CalcularIndemnizacao(percentagemFranquia);

            int idIndemnizacao = _indemnizacaoDAL.Inserir(indemnizacao);
            indemnizacao.IdIndemnizacao = idIndemnizacao;

            // Actualiza o estado do sinistro (passou para EmAnalise)
            _sinistroDAL.AtualizarEstado(sinistro.IdSinistro, sinistro.Estado);

            return indemnizacao;
        }

        /// <summary>
        /// Verifica explicitamente se um determinado valor respeita o limite
        /// de cobertura contratado numa apólice.
        /// </summary>
        public bool VerificarLimiteCobertura(int idApolice, decimal valorIndemnizacao)
        {
            var apolice = _apoliceDAL.ObterPorId(idApolice);
            if (apolice == null)
                throw new InvalidOperationException("Apólice não encontrada.");

            return apolice.VerificarLimiteCobertura(valorIndemnizacao);
        }

        public void AprovarSinistro(int idSinistro)
        {
            _sinistroDAL.AtualizarEstado(idSinistro, EstadoSinistro.Aprovado);
        }

        public void RejeitarSinistro(int idSinistro)
        {
            _sinistroDAL.AtualizarEstado(idSinistro, EstadoSinistro.Rejeitado);
        }

        public void RegistarPagamentoIndemnizacao(int idIndemnizacao, decimal valorPago)
        {
            _indemnizacaoDAL.RegistarPagamento(idIndemnizacao, valorPago);
        }

        // ===================================================================
        // PROCESSAMENTO DE RENOVAÇÃO
        // ===================================================================

        /// <summary>
        /// Processa a renovação de uma apólice específica, prolongando o
        /// período de vigência e actualizando a base de dados.
        /// </summary>
        public DateTime ProcessarRenovacaoApolice(int idApolice, int mesesRenovacao = 12)
        {
            var apolice = _apoliceDAL.ObterPorId(idApolice);
            if (apolice == null)
                throw new InvalidOperationException("Apólice não encontrada.");

            DateTime novaData = apolice.ProcessarRenovacao(mesesRenovacao);
            _apoliceDAL.AtualizarApolice(apolice);

            return novaData;
        }

        /// <summary>
        /// Lista todas as apólices próximas da expiração (renováveis),
        /// úteis para campanhas de renovação automática.
        /// </summary>
        public List<Apolice> ListarApolicesParaRenovar(int diasAntecedencia = 30) =>
            _apoliceDAL.ListarParaRenovar(diasAntecedencia);

        /// <summary>
        /// Processa em lote a renovação de todas as apólices que expiram
        /// dentro do número de dias indicado. Devolve quantas foram renovadas.
        /// </summary>
        public int ProcessarRenovacoesEmLote(int diasAntecedencia = 30, int mesesRenovacao = 12)
        {
            var apolices = ListarApolicesParaRenovar(diasAntecedencia);
            int contador = 0;

            foreach (var apolice in apolices)
            {
                apolice.ProcessarRenovacao(mesesRenovacao);
                _apoliceDAL.AtualizarApolice(apolice);
                contador++;
            }

            return contador;
        }

        // ===================================================================
        // RELATÓRIO DE SINISTROS
        // ===================================================================

        /// <summary>
        /// Gera um relatório de sinistros (opcionalmente filtrado por período),
        /// devolvendo dados agregados prontos para apresentação ou exportação.
        /// </summary>
        public List<Dictionary<string, object>> GerarRelatorioSinistros(
            DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            return _sinistroDAL.ObterRelatorio(dataInicio, dataFim);
        }

        /// <summary>
        /// Gera um resumo estatístico do relatório de sinistros:
        /// total de sinistros, valor total reclamado, total indemnizado e
        /// distribuição por estado.
        /// </summary>
        public ResumoRelatorioSinistros GerarResumoEstatistico(DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var dados = GerarRelatorioSinistros(dataInicio, dataFim);

            var resumo = new ResumoRelatorioSinistros
            {
                TotalSinistros = dados.Count,
                ValorTotalReclamado = dados.Sum(d => Convert.ToDecimal(d["valor_reclamado"] ?? 0m)),
                ValorTotalIndemnizado = dados.Sum(d => d["valor_pago"] != null
                    ? Convert.ToDecimal(d["valor_pago"])
                    : 0m),
                SinistrosPorEstado = dados
                    .GroupBy(d => d["estado_sinistro"]?.ToString() ?? "Desconhecido")
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return resumo;
        }
    }

    /// <summary>DTO com o resumo estatístico do relatório de sinistros.</summary>
    public class ResumoRelatorioSinistros
    {
        public int TotalSinistros { get; set; }
        public decimal ValorTotalReclamado { get; set; }
        public decimal ValorTotalIndemnizado { get; set; }
        public Dictionary<string, int> SinistrosPorEstado { get; set; } = new Dictionary<string, int>();
    }
}
