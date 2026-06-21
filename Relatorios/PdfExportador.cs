using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Relatorios
{
    /// <summary>
    /// Responsável por gerar documentos PDF a partir dos dados do sistema
    /// (lista de apólices e relatório de sinistros), usando QuestPDF.
    /// </summary>
    public static class PdfExportador
    {
        private static readonly CultureInfo CulturaAOA = new CultureInfo("pt-PT");

        static PdfExportador()
        {
            // Licença Community do QuestPDF (gratuita para pequenas empresas / uso não comercial)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // =====================================================================
        // EXPORTAÇÃO: LISTA DE APÓLICES
        // =====================================================================

        public static void ExportarListaApolices(
            List<Apolice> apolices,
            Dictionary<int, string> seguradosPorId,
            string caminhoFicheiro)
        {
            string[] cabecalhos = { "Nº Apólice", "Tipo", "Segurado", "Início", "Fim", "Prémio (AOA)", "Cobertura (AOA)", "Estado" };

            var linhas = apolices
                .OrderBy(a => a.NumeroApolice)
                .Select(a =>
                {
                    string nomeSegurado = seguradosPorId.TryGetValue(a.IdSegurado, out var nome) ? nome : $"ID {a.IdSegurado}";
                    return new[]
                    {
                        a.NumeroApolice,
                        a.TipoApolice,
                        nomeSegurado,
                        a.DataInicio.ToString("dd/MM/yyyy"),
                        a.DataFim.ToString("dd/MM/yyyy"),
                        a.PremioMensal.ToString("N2", CulturaAOA),
                        a.ValorCobertura.ToString("N2", CulturaAOA),
                        TraduzirEstado(a.Estado)
                    };
                })
                .ToList();

            float[] larguras = { 85, 70, 150, 60, 60, 80, 90, 65 };

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(c => CabecalhoDocumento(c, "Listagem de Apólices",
                        $"Total de apólices: {apolices.Count}"));

                    page.Content().PaddingTop(10).Element(c => TabelaGenerica(c, cabecalhos, larguras, linhas));

                    page.Footer().Element(RodapeDocumento);
                });
            }).GeneratePdf(caminhoFicheiro);
        }

        // =====================================================================
        // EXPORTAÇÃO: RELATÓRIO DE SINISTROS
        // =====================================================================

        public static void ExportarRelatorioSinistros(
            List<Dictionary<string, object>> dadosRelatorio,
            ResumoRelatorioSinistros resumo,
            DateTime? dataInicio,
            DateTime? dataFim,
            string caminhoFicheiro)
        {
            string subtitulo = dataInicio.HasValue && dataFim.HasValue
                ? $"Período: {dataInicio:dd/MM/yyyy} a {dataFim:dd/MM/yyyy}"
                : "Período: Todos os registos";

            string[] cabecalhos = { "Nº Sinistro", "Nº Apólice", "Tipo", "Segurado", "Data", "Reclamado (AOA)", "Indemnizado (AOA)", "Estado Sinistro", "Indemnização" };
            float[] larguras = { 75, 75, 60, 130, 60, 80, 85, 75, 75 };

            var linhas = dadosRelatorio.Select(linha => new[]
            {
                ObterTexto(linha, "numero_sinistro"),
                ObterTexto(linha, "numero_apolice"),
                TraduzirTipoApolice(ObterTexto(linha, "tipo_apolice")),
                ObterTexto(linha, "nome_segurado"),
                ObterData(linha, "data_ocorrencia"),
                ObterValor(linha, "valor_reclamado"),
                ObterValor(linha, "valor_pago"),
                TraduzirEstadoTexto(ObterTexto(linha, "estado_sinistro")),
                TraduzirEstadoTexto(ObterTexto(linha, "estado_indemnizacao"))
            }).ToList();

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Element(c => CabecalhoDocumento(c, "Relatório de Sinistros", subtitulo));

                    page.Content().PaddingTop(10).Column(col =>
                    {
                        col.Item().Element(c => BlocoResumo(c, resumo));
                        col.Item().PaddingTop(14).Element(c => TabelaGenerica(c, cabecalhos, larguras, linhas));
                    });

                    page.Footer().Element(RodapeDocumento);
                });
            }).GeneratePdf(caminhoFicheiro);
        }

        // =====================================================================
        // ELEMENTOS REUTILIZÁVEIS
        // =====================================================================

        /// <summary>Constrói uma tabela genérica (cabeçalho + linhas zebradas) a partir de arrays de texto.</summary>
        private static void TabelaGenerica(IContainer container, string[] cabecalhos, float[] larguras, List<string[]> linhas)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var largura in larguras)
                        columns.ConstantColumn(largura);
                });

                table.Header(header =>
                {
                    foreach (var titulo in cabecalhos)
                    {
                        header.Cell().Background(Colors.Blue.Darken2).Padding(5)
                            .Text(titulo).FontColor(Colors.White).Bold().FontSize(8.5f);
                    }
                });

                bool linhaPar = false;
                foreach (var linha in linhas)
                {
                    string corFundo = linhaPar ? Colors.Grey.Lighten4 : Colors.White;

                    foreach (var valor in linha)
                    {
                        table.Cell().Background(corFundo).Padding(5)
                            .Text(string.IsNullOrEmpty(valor) ? "-" : valor).FontSize(8.5f);
                    }

                    linhaPar = !linhaPar;
                }
            });
        }

        private static void CabecalhoDocumento(IContainer container, string titulo, string subtitulo)
        {
            container.Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(c =>
                    {
                        c.Item().Text("Sistema de Gestão de Seguros").FontSize(11).Bold().FontColor(Colors.Blue.Darken2);
                        c.Item().Text(titulo).FontSize(16).Bold();
                        c.Item().Text(subtitulo).FontSize(9).FontColor(Colors.Grey.Darken1);
                    });
                    row.ConstantItem(180).Column(c =>
                    {
                        c.Item().AlignRight().Text($"Emitido em: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(8);
                    });
                });
                col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
            });
        }

        private static void RodapeDocumento(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Darken1);
                text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                text.TotalPages().FontSize(8).FontColor(Colors.Grey.Darken1);
            });
        }

        private static void BlocoResumo(IContainer container, ResumoRelatorioSinistros resumo)
        {
            container.Background(Colors.Blue.Lighten5).Padding(12).Row(row =>
            {
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Total de Sinistros").FontSize(8).FontColor(Colors.Grey.Darken1);
                    c.Item().Text(resumo.TotalSinistros.ToString()).FontSize(14).Bold();
                });
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Valor Total Reclamado").FontSize(8).FontColor(Colors.Grey.Darken1);
                    c.Item().Text(resumo.ValorTotalReclamado.ToString("N2", CulturaAOA) + " AOA").FontSize(14).Bold();
                });
                row.RelativeItem().Column(c =>
                {
                    c.Item().Text("Valor Total Indemnizado").FontSize(8).FontColor(Colors.Grey.Darken1);
                    c.Item().Text(resumo.ValorTotalIndemnizado.ToString("N2", CulturaAOA) + " AOA").FontSize(14).Bold();
                });
                row.RelativeItem(1.4f).Column(c =>
                {
                    c.Item().Text("Sinistros por Estado").FontSize(8).FontColor(Colors.Grey.Darken1);
                    foreach (var par in resumo.SinistrosPorEstado)
                        c.Item().Text($"{TraduzirEstadoTexto(par.Key)}: {par.Value}").FontSize(9);
                });
            });
        }

        // =====================================================================
        // HELPERS DE FORMATAÇÃO
        // =====================================================================

        private static string ObterTexto(Dictionary<string, object> linha, string chave) =>
            linha.TryGetValue(chave, out var valor) && valor != null ? valor.ToString() : "-";

        private static string ObterData(Dictionary<string, object> linha, string chave) =>
            linha.TryGetValue(chave, out var valor) && valor is DateTime dt
                ? dt.ToString("dd/MM/yyyy")
                : "-";

        private static string ObterValor(Dictionary<string, object> linha, string chave)
        {
            if (!linha.TryGetValue(chave, out var valor) || valor == null) return "-";
            return Convert.ToDecimal(valor).ToString("N2", CulturaAOA);
        }

        private static string TraduzirEstado(EstadoApolice estado) => estado switch
        {
            EstadoApolice.Ativa => "Ativa",
            EstadoApolice.Expirada => "Expirada",
            EstadoApolice.Cancelada => "Cancelada",
            EstadoApolice.Renovada => "Renovada",
            _ => estado.ToString()
        };

        private static string TraduzirEstadoTexto(string estadoBd)
        {
            if (string.IsNullOrEmpty(estadoBd) || estadoBd == "-") return "-";
            return estadoBd.ToUpper() switch
            {
                "REGISTADO" => "Registado",
                "EM_ANALISE" => "Em Análise",
                "APROVADO" => "Aprovado",
                "REJEITADO" => "Rejeitado",
                "ENCERRADO" => "Encerrado",
                "PENDENTE" => "Pendente",
                "PAGA" => "Paga",
                "RECUSADA" => "Recusada",
                _ => estadoBd
            };
        }

        private static string TraduzirTipoApolice(string tipoBd)
        {
            if (string.IsNullOrEmpty(tipoBd)) return "-";
            return tipoBd.ToUpper() switch
            {
                "AUTOMOVEL" => "Automóvel",
                "HABITACAO" => "Habitação",
                "SAUDE" => "Saúde",
                _ => tipoBd
            };
        }
    }
}
