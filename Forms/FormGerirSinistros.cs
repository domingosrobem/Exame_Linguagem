using System;
using System.Linq;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormGerirSinistros : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();
        private Sinistro _sinistroSelecionado;

        public FormGerirSinistros()
        {
            InitializeComponent();
        }

        private void FormGerirSinistros_Load(object sender, EventArgs e)
        {
            CarregarSinistros();
        }

        private void CarregarSinistros()
        {
            try
            {
                var sinistros = _gestor.ListarTodosSinistros();
                dgvSinistros.DataSource = sinistros.Select(s => new
                {
                    s.IdSinistro,
                    s.NumeroSinistro,
                    s.IdApolice,
                    s.DataOcorrencia,
                    s.Descricao,
                    s.ValorReclamado,
                    s.Estado
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar sinistros: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSinistros_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvSinistros.CurrentRow == null) return;

            int idSinistro = Convert.ToInt32(dgvSinistros.CurrentRow.Cells["IdSinistro"].Value);
            CarregarDetalhe(idSinistro);
        }

        private void CarregarDetalhe(int idSinistro)
        {
            try
            {
                var apolice = _gestor.ObterApolice(
                    Convert.ToInt32(dgvSinistros.CurrentRow.Cells["IdApolice"].Value));

                lblApoliceInfo.Text = apolice != null
                    ? $"Apólice: {apolice.NumeroApolice} ({apolice.TipoApolice})  |  Limite de Cobertura: {apolice.ValorCobertura:N2} AOA"
                    : "Apólice não encontrada.";

                txtPercentagemFranquia.Text = "0";
                lblResultadoIndemnizacao.Text = "";

                _sinistroSelecionado = new Sinistro { IdSinistro = idSinistro };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar detalhe: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCalcularIndemnizacao_Click(object sender, EventArgs e)
        {
            try
            {
                if (_sinistroSelecionado == null)
                {
                    MessageBox.Show("Selecione um sinistro na lista.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal franquia = decimal.TryParse(txtPercentagemFranquia.Text, out var f) ? f / 100m : 0m;

                var indemnizacao = _gestor.CalcularEPersistirIndemnizacao(
                    _sinistroSelecionado.IdSinistro, franquia);

                lblResultadoIndemnizacao.Text =
                    $"Indemnização calculada: {indemnizacao.ValorCalculado:N2} AOA\n" +
                    $"Observações: {indemnizacao.Observacoes}";
                lblResultadoIndemnizacao.ForeColor = System.Drawing.Color.DarkGreen;

                CarregarSinistros();
            }
            catch (Exception ex)
            {
                lblResultadoIndemnizacao.ForeColor = System.Drawing.Color.DarkRed;
                lblResultadoIndemnizacao.Text = "Erro: " + ex.Message;
            }
        }

        private void btnAprovar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_sinistroSelecionado == null) return;
                _gestor.AprovarSinistro(_sinistroSelecionado.IdSinistro);
                MessageBox.Show("Sinistro aprovado.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarSinistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejeitar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_sinistroSelecionado == null) return;
                _gestor.RejeitarSinistro(_sinistroSelecionado.IdSinistro);
                MessageBox.Show("Sinistro rejeitado.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarSinistros();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
