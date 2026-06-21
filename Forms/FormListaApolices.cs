using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;
using SistemaSeguros.Relatorios;

namespace SistemaSeguros.Forms
{
    public partial class FormListaApolices : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();

        public FormListaApolices()
        {
            InitializeComponent();
        }

        private void FormListaApolices_Load(object sender, EventArgs e)
        {
            CarregarApolices();
        }

        private void CarregarApolices()
        {
            try
            {
                var todas = _gestor.ListarApolices();
                AplicarFiltro(todas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar apólices: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AplicarFiltro(List<Apolice> todas)
        {
            string filtro = cmbFiltroTipo.SelectedItem?.ToString();

            var filtradas = string.IsNullOrEmpty(filtro) || filtro == "Todos"
                ? todas
                : todas.Where(a => a.TipoApolice == filtro).ToList();

            // Guarda a lista de objetos completos para uso pelos botões (editar/eliminar)
            dgvApolices.Tag = filtradas;

            dgvApolices.DataSource = filtradas.Select(a => new
            {
                a.IdApolice,
                a.NumeroApolice,
                Tipo = a.TipoApolice,
                a.DataInicio,
                a.DataFim,
                Premio = a.PremioMensal,
                Cobertura = a.ValorCobertura,
                a.Estado
            }).ToList();
        }

        private void cmbFiltroTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                AplicarFiltro(_gestor.ListarApolices());
            }
            catch { }
        }

        private Apolice ObterApoliceSelecionada()
        {
            if (dgvApolices.CurrentRow == null) return null;
            int idApolice = Convert.ToInt32(dgvApolices.CurrentRow.Cells["IdApolice"].Value);
            return _gestor.ObterApolice(idApolice);
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            var apolice = ObterApoliceSelecionada();
            if (apolice == null)
            {
                MessageBox.Show("Selecione uma apólice na lista para editar.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var formEditar = new FormEditarApolice(apolice.IdApolice))
            {
                if (formEditar.ShowDialog() == DialogResult.OK)
                    CarregarApolices();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var apolice = ObterApoliceSelecionada();
            if (apolice == null)
            {
                MessageBox.Show("Selecione uma apólice na lista para eliminar.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Tem a certeza que deseja eliminar definitivamente a apólice \"{apolice.NumeroApolice}\"?\n\n" +
                "Esta ação não pode ser revertida. Se a apólice tiver sinistros associados, " +
                "considere usar \"Cancelar Apólice\" em alternativa.",
                "Confirmar eliminação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                _gestor.RemoverApolice(apolice.IdApolice);
                MessageBox.Show("Apólice eliminada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarApolices();
            }
            catch (InvalidOperationException ex)
            {
                // Caso típico: apólice tem sinistros associados (associação N..1)
                MessageBox.Show(ex.Message, "Não é possível eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao eliminar apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelarApolice_Click(object sender, EventArgs e)
        {
            var apolice = ObterApoliceSelecionada();
            if (apolice == null)
            {
                MessageBox.Show("Selecione uma apólice na lista para cancelar.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Cancelar a apólice \"{apolice.NumeroApolice}\"?\n\n" +
                "A apólice deixa de estar activa, mas permanece no histórico (sinistros incluídos).",
                "Confirmar cancelamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                _gestor.CancelarApolice(apolice.IdApolice);
                MessageBox.Show("Apólice cancelada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarApolices();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cancelar apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            try
            {
                var lista = (List<Apolice>)dgvApolices.Tag
                            ?? _gestor.ListarApolices();

                using (var sfd = new SaveFileDialog
                {
                    Filter = "Ficheiro PDF (*.pdf)|*.pdf",
                    FileName = $"Apolices_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                })
                {
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    var seguradosPorId = _gestor.ListarSegurados().ToDictionary(s => s.IdSegurado, s => s.Nome);

                    PdfExportador.ExportarListaApolices(lista, seguradosPorId, sfd.FileName);

                    MessageBox.Show("PDF gerado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao exportar PDF: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
