using SistemaSeguros.DAL;
using SistemaSeguros.Forms;
using SistemaSeguros.Models;
using System;
using System.Windows.Forms;

namespace SistemaSeguros
{
    public partial class Frm_Login : Form
    {
        private readonly UtilizadorDAL _utilizadorDAL = new UtilizadorDAL();

        public Frm_Login()
        {
            InitializeComponent();
        }

        // ── Entrar ──────────────────────────────────────────────────────────
        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string email = txtEmail.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrEmpty(nome) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Por favor, preencha todos os campos.",
                                "Campos obrigatórios",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            Utilizador utilizador = _utilizadorDAL.Autenticar(email, senha);

            if (utilizador == null)
            {
                MessageBox.Show("Email ou senha incorrectos. Tente novamente.",
                                "Acesso negado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                txtSenha.Clear();
                txtSenha.Focus();
                return;
            }

            MessageBox.Show($"Bem-vindo, {utilizador.Nome}!",
                            "Login efectuado",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            this.Hide();

            FormPrincipal principal = new FormPrincipal();
            principal.ShowDialog();
            
                        
        }

        // ── Limpar ──────────────────────────────────────────────────────────
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtEmail.Clear();
            txtSenha.Clear();
            txtNome.Focus();
        }

        // ── Tecla Enter navega entre campos ─────────────────────────────────
        private void txtNome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtEmail.Focus();
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) txtSenha.Focus();
        }

        private void txtSenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnEntrar_Click(sender, e);
        }
    }
}