using System;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormRegistarSinistro : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();

        public FormRegistarSinistro()
        {
            InitializeComponent();
        }

        private void FormRegistarSinistro_Load(object sender, EventArgs e)
        {
            try
            {
                var apolices = _gestor.ListarApolices();
                cmbApolice.DataSource = apolices;
                cmbApolice.DisplayMember = "NumeroApolice";
                cmbApolice.ValueMember = "IdApolice";

                dtpOcorrencia.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar apólices: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbApolice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbApolice.SelectedItem is Apolice apolice)
            {
                lblInfoApolice.Text =
                    $"Tipo: {apolice.TipoApolice}  |  Cobertura: {apolice.ValorCobertura:N2} AOA  |  " +
                    $"Vigência: {apolice.DataInicio:dd/MM/yyyy} a {apolice.DataFim:dd/MM/yyyy}  |  Estado: {apolice.Estado}";
            }
        }

        private void btnRegistar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbApolice.SelectedValue == null)
                {
                    MessageBox.Show("Selecione uma apólice.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescricao.Text))
                {
                    MessageBox.Show("Indique uma descrição do sinistro.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtValorReclamado.Text, out decimal valorReclamado) || valorReclamado <= 0)
                {
                    MessageBox.Show("Indique um valor reclamado válido.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var sinistro = new Sinistro
                {
                    IdApolice = (int)cmbApolice.SelectedValue,
                    DataOcorrencia = dtpOcorrencia.Value,
                    Descricao = txtDescricao.Text.Trim(),
                    ValorReclamado = valorReclamado
                };

                int idSinistro = _gestor.RegistarSinistro(sinistro);

                MessageBox.Show($"Sinistro registado com sucesso! (ID: {idSinistro})", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registar sinistro: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
