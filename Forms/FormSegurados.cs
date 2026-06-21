using System;
using System.Windows.Forms;
using SistemaSeguros.Models;
using SistemaSeguros.Negocio;

namespace SistemaSeguros.Forms
{
    public partial class FormSegurados : Form
    {
        private readonly GestorSeguros _gestor = new GestorSeguros();
        private int _idSeguradoEmEdicao = 0; // 0 = modo "novo"

        public FormSegurados()
        {
            InitializeComponent();
        }

        private void FormSegurados_Load(object sender, EventArgs e)
        {
            CarregarSegurados();
            AtualizarModoFormulario(emEdicao: false);
        }

        private void CarregarSegurados()
        {
            try
            {
                dgvSegurados.DataSource = null;
                dgvSegurados.DataSource = _gestor.ListarSegurados();

                if (dgvSegurados.Columns["Apolices"] != null)
                    dgvSegurados.Columns["Apolices"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar segurados: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            AtualizarModoFormulario(emEdicao: false);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtNif.Text))
                {
                    MessageBox.Show("Nome e NIF são obrigatórios.", "Validação",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var segurado = new Segurado
                {
                    IdSegurado = _idSeguradoEmEdicao,
                    Nome = txtNome.Text.Trim(),
                    Nif = txtNif.Text.Trim(),
                    DataNascimento = dtpNascimento.Value,
                    Morada = txtMorada.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                if (_idSeguradoEmEdicao == 0)
                {
                    _gestor.RegistarSegurado(segurado);
                    MessageBox.Show("Segurado registado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _gestor.AtualizarSegurado(segurado);
                    MessageBox.Show("Segurado atualizado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimparCampos();
                AtualizarModoFormulario(emEdicao: false);
                CarregarSegurados();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar segurado: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvSegurados.CurrentRow?.DataBoundItem is Segurado segurado)
            {
                _idSeguradoEmEdicao = segurado.IdSegurado;
                txtNome.Text = segurado.Nome;
                txtNif.Text = segurado.Nif;
                dtpNascimento.Value = segurado.DataNascimento;
                txtMorada.Text = segurado.Morada;
                txtTelefone.Text = segurado.Telefone;
                txtEmail.Text = segurado.Email;

                AtualizarModoFormulario(emEdicao: true);
                txtNome.Focus();
            }
            else
            {
                MessageBox.Show("Selecione um segurado na lista para editar.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!(dgvSegurados.CurrentRow?.DataBoundItem is Segurado segurado))
            {
                MessageBox.Show("Selecione um segurado na lista para eliminar.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacao = MessageBox.Show(
                $"Tem a certeza que deseja eliminar o segurado \"{segurado.Nome}\"?\n\nEsta ação não pode ser revertida.",
                "Confirmar eliminação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                _gestor.RemoverSegurado(segurado.IdSegurado);
                MessageBox.Show("Segurado eliminado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCampos();
                AtualizarModoFormulario(emEdicao: false);
                CarregarSegurados();
            }
            catch (InvalidOperationException ex)
            {
                // Caso típico: segurado tem apólices associadas (agregação 1..*)
                MessageBox.Show(ex.Message, "Não é possível eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao eliminar segurado: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelarEdicao_Click(object sender, EventArgs e)
        {
            LimparCampos();
            AtualizarModoFormulario(emEdicao: false);
        }

        private void AtualizarModoFormulario(bool emEdicao)
        {
            if (!emEdicao) _idSeguradoEmEdicao = 0;

            grpDados.Text = emEdicao ? "Editar Segurado" : "Novo Segurado";
            btnGuardar.Text = emEdicao ? "Guardar Alterações" : "Guardar";
            btnCancelarEdicao.Visible = emEdicao;
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtNif.Clear();
            txtMorada.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            dtpNascimento.Value = DateTime.Now.AddYears(-25);
            txtNome.Focus();
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPesquisa.Text))
                    CarregarSegurados();
                else
                    dgvSegurados.DataSource = _gestor.ListarSegurados()
                        .FindAll(s => s.Nome.ToLower().Contains(txtPesquisa.Text.ToLower())
                                   || s.Nif.Contains(txtPesquisa.Text));
            }
            catch { /* evita exceção durante digitação */ }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
