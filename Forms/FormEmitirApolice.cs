using System;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormEmitirApolice : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();

        public FormEmitirApolice()
        {
            InitializeComponent();
        }

        private void FormEmitirApolice_Load(object sender, EventArgs e)
        {
            CarregarSegurados();
            cmbTipoCoberturaAuto.DataSource = Enum.GetValues(typeof(TipoCoberturaAuto));
            cmbTipoImovel.DataSource = Enum.GetValues(typeof(TipoImovel));
            cmbPlanoSaude.DataSource = Enum.GetValues(typeof(PlanoSaude));

            dtpInicio.Value = DateTime.Now;
            dtpFim.Value = DateTime.Now.AddYears(1);

            cmbTipoApolice.SelectedIndexChanged += cmbTipoApolice_SelectedIndexChanged;
            cmbTipoApolice.SelectedIndex = 0;
        }

        private void CarregarSegurados()
        {
            cmbSegurado.DataSource = _gestor.ListarSegurados();
            cmbSegurado.DisplayMember = "Nome";
            cmbSegurado.ValueMember = "IdSegurado";
        }

        private void cmbTipoApolice_SelectedIndexChanged(object sender, EventArgs e)
        {
            panelAutomovel.Visible = cmbTipoApolice.SelectedIndex == 0;
            panelHabitacao.Visible = cmbTipoApolice.SelectedIndex == 1;
            panelSaude.Visible = cmbTipoApolice.SelectedIndex == 2;
        }

        private void btnCalcularPremio_Click(object sender, EventArgs e)
        {
            try
            {
                decimal premio = ConstruirApolice(0).CalcularPremioBase();
                txtPremioMensal.Text = premio.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível calcular o prémio: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEmitir_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSegurado.SelectedValue == null)
                {
                    MessageBox.Show("Selecione um segurado.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idSegurado = (int)cmbSegurado.SelectedValue;
                decimal valorCobertura = ObterDecimal(txtValorCobertura.Text, "Valor de cobertura");
                decimal premioInformado = decimal.TryParse(txtPremioMensal.Text, out var p) ? p : 0m;

                int idApolice;
                string tipo;

                switch (cmbTipoApolice.SelectedIndex)
                {
                    case 0: // Automóvel
                        var auto = (ApoliceAutomovel)ConstruirApolice(idSegurado);
                        auto.ValorCobertura = valorCobertura;
                        auto.PremioMensal = premioInformado;
                        idApolice = _gestor.EmitirApoliceAutomovel(auto);
                        tipo = "Automóvel";
                        break;

                    case 1: // Habitação
                        var hab = (ApoliceHabitacao)ConstruirApolice(idSegurado);
                        hab.ValorCobertura = valorCobertura;
                        hab.PremioMensal = premioInformado;
                        idApolice = _gestor.EmitirApoliceHabitacao(hab);
                        tipo = "Habitação";
                        break;

                    case 2: // Saúde
                        var sau = (ApoliceSaude)ConstruirApolice(idSegurado);
                        sau.ValorCobertura = valorCobertura;
                        sau.PremioMensal = premioInformado;
                        idApolice = _gestor.EmitirApoliceSaude(sau);
                        tipo = "Saúde";
                        break;

                    default:
                        throw new InvalidOperationException("Tipo de apólice inválido.");
                }

                MessageBox.Show($"Apólice de {tipo} emitida com sucesso! (ID: {idApolice})", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao emitir apólice: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Constrói o objecto Apolice concreto consoante o tipo selecionado, sem persistir.</summary>
        private Apolice ConstruirApolice(int idSegurado)
        {
            decimal cobertura = decimal.TryParse(txtValorCobertura.Text, out var c) ? c : 0m;

            switch (cmbTipoApolice.SelectedIndex)
            {
                case 0:
                    return new ApoliceAutomovel(
                        numeroApolice: null,
                        idSegurado: idSegurado,
                        dataInicio: dtpInicio.Value,
                        dataFim: dtpFim.Value,
                        premioMensal: 0,
                        valorCobertura: cobertura,
                        matricula: txtMatricula.Text.Trim(),
                        marca: txtMarca.Text.Trim(),
                        modelo: txtModelo.Text.Trim(),
                        anoVeiculo: (int)nudAno.Value,
                        tipoCobertura: (TipoCoberturaAuto)cmbTipoCoberturaAuto.SelectedItem);

                case 1:
                    return new ApoliceHabitacao(
                        numeroApolice: null,
                        idSegurado: idSegurado,
                        dataInicio: dtpInicio.Value,
                        dataFim: dtpFim.Value,
                        premioMensal: 0,
                        valorCobertura: cobertura,
                        moradaImovel: txtMoradaImovel.Text.Trim(),
                        tipoImovel: (TipoImovel)cmbTipoImovel.SelectedItem,
                        areaM2: ObterDecimal(txtAreaM2.Text, "Área"),
                        valorImovel: ObterDecimal(txtValorImovel.Text, "Valor do imóvel"));

                case 2:
                    return new ApoliceSaude(
                        numeroApolice: null,
                        idSegurado: idSegurado,
                        dataInicio: dtpInicio.Value,
                        dataFim: dtpFim.Value,
                        premioMensal: 0,
                        valorCobertura: cobertura,
                        plano: (PlanoSaude)cmbPlanoSaude.SelectedItem,
                        numBeneficiarios: (int)nudBeneficiarios.Value,
                        temCoberturaDentaria: chkDentaria.Checked);

                default:
                    throw new InvalidOperationException("Selecione um tipo de apólice.");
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
            this.Close();
        }
    }
}
