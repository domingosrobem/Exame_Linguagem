using System;
using System.Linq;
using System.Windows.Forms;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormRenovacoes : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();

        public FormRenovacoes()
        {
            InitializeComponent();
        }

        private void FormRenovacoes_Load(object sender, EventArgs e)
        {
            CarregarApolicesParaRenovar();
        }

        private void CarregarApolicesParaRenovar()
        {
            try
            {
                int dias = (int)nudDiasAntecedencia.Value;
                var apolices = _gestor.ListarApolicesParaRenovar(dias);

                dgvApolices.DataSource = apolices.Select(a => new
                {
                    a.IdApolice,
                    a.NumeroApolice,
                    Tipo = a.TipoApolice,
                    a.DataFim,
                    a.PremioMensal,
                    a.Estado
                }).ToList();

                lblTotal.Text = $"Total de apólices a renovar: {apolices.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar apólices: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarApolicesParaRenovar();
        }

        private void btnRenovarSelecionada_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvApolices.CurrentRow == null)
                {
                    MessageBox.Show("Selecione uma apólice na lista.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idApolice = Convert.ToInt32(dgvApolices.CurrentRow.Cells["IdApolice"].Value);
                int meses = (int)nudMesesRenovacao.Value;

                DateTime novaData = _gestor.ProcessarRenovacaoApolice(idApolice, meses);

                MessageBox.Show($"Apólice renovada com sucesso! Nova data de fim: {novaData:dd/MM/yyyy}",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CarregarApolicesParaRenovar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao renovar apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRenovarTodas_Click(object sender, EventArgs e)
        {
            try
            {
                var confirmacao = MessageBox.Show(
                    "Deseja processar a renovação em lote de todas as apólices listadas?",
                    "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacao != DialogResult.Yes) return;

                int dias = (int)nudDiasAntecedencia.Value;
                int meses = (int)nudMesesRenovacao.Value;

                int total = _gestor.ProcessarRenovacoesEmLote(dias, meses);

                MessageBox.Show($"{total} apólice(s) renovada(s) com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CarregarApolicesParaRenovar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao processar renovações: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
