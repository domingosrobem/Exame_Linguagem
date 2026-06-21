using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SistemaSeguros.Negocio;
using SistemaSeguros.Relatorios;

namespace SistemaSeguros.Forms
{
    public partial class FormRelatorioSinistros : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();

        // Guarda o último resultado gerado, para reaproveitar na exportação PDF
        // sem repetir a consulta à base de dados.
        private List<Dictionary<string, object>> _ultimosDados;
        private ResumoRelatorioSinistros _ultimoResumo;
        private DateTime? _ultimaDataInicio;
        private DateTime? _ultimaDataFim;

        public FormRelatorioSinistros()
        {
            InitializeComponent();
        }

        private void FormRelatorioSinistros_Load(object sender, EventArgs e)
        {
            dtpInicio.Value = DateTime.Now.AddMonths(-6);
            dtpFim.Value = DateTime.Now;
            GerarRelatorio();
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            GerarRelatorio();
        }

        private void GerarRelatorio()
        {
            try
            {
                DateTime? inicio = chkFiltrarPeriodo.Checked ? dtpInicio.Value : (DateTime?)null;
                DateTime? fim = chkFiltrarPeriodo.Checked ? dtpFim.Value : (DateTime?)null;

                var dados = _gestor.GerarRelatorioSinistros(inicio, fim);
                var resumo = _gestor.GerarResumoEstatistico(inicio, fim);

                dgvRelatorio.DataSource = dados;

                lblResumo.Text =
                    $"Total de Sinistros: {resumo.TotalSinistros}    |    " +
                    $"Valor Total Reclamado: {resumo.ValorTotalReclamado:N2} AOA    |    " +
                    $"Valor Total Indemnizado (pago): {resumo.ValorTotalIndemnizado:N2} AOA";

                txtPorEstado.Clear();
                foreach (var par in resumo.SinistrosPorEstado)
                    txtPorEstado.AppendText($"{par.Key}: {par.Value}\r\n");

                // guarda para exportação
                _ultimosDados = dados;
                _ultimoResumo = resumo;
                _ultimaDataInicio = inicio;
                _ultimaDataFim = fim;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gerar relatório: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            try
            {
                if (_ultimosDados == null || _ultimosDados.Count == 0)
                {
                    MessageBox.Show("Não existem dados para exportar. Gere o relatório primeiro.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var sfd = new SaveFileDialog
                {
                    Filter = "Ficheiro PDF (*.pdf)|*.pdf",
                    FileName = $"RelatorioSinistros_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                })
                {
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    PdfExportador.ExportarRelatorioSinistros(
                        _ultimosDados, _ultimoResumo, _ultimaDataInicio, _ultimaDataFim, sfd.FileName);

                    var confirmacao = MessageBox.Show(
                        "PDF gerado com sucesso! Deseja abrir o ficheiro agora?",
                        "Sucesso", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (confirmacao == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = sfd.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar PDF: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void chkFiltrarPeriodo_CheckedChanged(object sender, EventArgs e)
        {
            dtpInicio.Enabled = chkFiltrarPeriodo.Checked;
            dtpFim.Enabled = chkFiltrarPeriodo.Checked;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
