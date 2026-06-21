using System;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormEditarApolice : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();
        private readonly int _idApolice;
        private Apolice _apoliceOriginal;

        public FormEditarApolice(int idApolice)
        {
            InitializeComponent();
            _idApolice = idApolice;
        }

        private void FormEditarApolice_Load(object sender, EventArgs e)
        {
            try
            {
                cmbTipoCoberturaAuto.DataSource = Enum.GetValues(typeof(TipoCoberturaAuto));
                cmbTipoImovel.DataSource = Enum.GetValues(typeof(TipoImovel));
                cmbPlanoSaude.DataSource = Enum.GetValues(typeof(PlanoSaude));
                cmbEstado.DataSource = Enum.GetValues(typeof(EstadoApolice));

                _apoliceOriginal = _gestor.ObterApolice(_idApolice);
                if (_apoliceOriginal == null)
                {
                    MessageBox.Show("Apólice não encontrada.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                var segurado = _gestor.ObterSegurado(_apoliceOriginal.IdSegurado);

                lblTitulo.Text = $"Apólice: {_apoliceOriginal.NumeroApolice}  ({_apoliceOriginal.TipoApolice})";
                lblSeguradoInfo.Text = segurado != null
                    ? $"Segurado: {segurado.Nome}  (NIF: {segurado.Nif})"
                    : "Segurado não encontrado.";

                dtpInicio.Value = _apoliceOriginal.DataInicio;
                dtpFim.Value = _apoliceOriginal.DataFim;
                txtValorCobertura.Text = _apoliceOriginal.ValorCobertura.ToString("0.00");
                txtPremioMensal.Text = _apoliceOriginal.PremioMensal.ToString("0.00");
                cmbEstado.SelectedItem = _apoliceOriginal.Estado;

                switch (_apoliceOriginal)
                {
                    case ApoliceAutomovel auto:
                        panelAutomovel.Visible = true;
                        txtMatricula.Text = auto.Matricula;
                        txtMarca.Text = auto.Marca;
                        txtModelo.Text = auto.Modelo;
                        nudAno.Value = auto.AnoVeiculo;
                        cmbTipoCoberturaAuto.SelectedItem = auto.TipoCobertura;
                        break;

                    case ApoliceHabitacao hab:
                        panelHabitacao.Visible = true;
                        txtMoradaImovel.Text = hab.MoradaImovel;
                        cmbTipoImovel.SelectedItem = hab.TipoImovel;
                        txtAreaM2.Text = hab.AreaM2.ToString("0.00");
                        txtValorImovel.Text = hab.ValorImovel.ToString("0.00");
                        break;

                    case ApoliceSaude sau:
                        panelSaude.Visible = true;
                        cmbPlanoSaude.SelectedItem = sau.Plano;
                        nudBeneficiarios.Value = sau.NumBeneficiarios;
                        chkDentaria.Checked = sau.TemCoberturaDentaria;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtValorCobertura.Text, out decimal cobertura) || cobertura <= 0)
                {
                    MessageBox.Show("Indique um valor de cobertura válido.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtPremioMensal.Text, out decimal premio) || premio < 0)
                {
                    MessageBox.Show("Indique um prémio mensal válido.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (dtpFim.Value <= dtpInicio.Value)
                {
                    MessageBox.Show("A data de fim deve ser posterior à data de início.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _apoliceOriginal.DataInicio = dtpInicio.Value;
                _apoliceOriginal.DataFim = dtpFim.Value;
                _apoliceOriginal.ValorCobertura = cobertura;
                _apoliceOriginal.PremioMensal = premio;
                _apoliceOriginal.Estado = (EstadoApolice)cmbEstado.SelectedItem;

                switch (_apoliceOriginal)
                {
                    case ApoliceAutomovel auto:
                        auto.Matricula = txtMatricula.Text.Trim();
                        auto.Marca = txtMarca.Text.Trim();
                        auto.Modelo = txtModelo.Text.Trim();
                        auto.AnoVeiculo = (int)nudAno.Value;
                        auto.TipoCobertura = (TipoCoberturaAuto)cmbTipoCoberturaAuto.SelectedItem;
                        break;

                    case ApoliceHabitacao hab:
                        hab.MoradaImovel = txtMoradaImovel.Text.Trim();
                        hab.TipoImovel = (TipoImovel)cmbTipoImovel.SelectedItem;
                        hab.AreaM2 = ObterDecimal(txtAreaM2.Text, "Área");
                        hab.ValorImovel = ObterDecimal(txtValorImovel.Text, "Valor do imóvel");
                        break;

                    case ApoliceSaude sau:
                        sau.Plano = (PlanoSaude)cmbPlanoSaude.SelectedItem;
                        sau.NumBeneficiarios = (int)nudBeneficiarios.Value;
                        sau.TemCoberturaDentaria = chkDentaria.Checked;
                        break;
                }

                _gestor.AtualizarApolice(_apoliceOriginal);

                MessageBox.Show("Apólice atualizada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal ObterDecimal(string texto, string nomeCampo)
        {
            if (!decimal.TryParse(texto, out decimal valor) || valor < 0)
                throw new ArgumentException($"O campo '{nomeCampo}' deve ser um valor numérico válido.");
            return valor;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
