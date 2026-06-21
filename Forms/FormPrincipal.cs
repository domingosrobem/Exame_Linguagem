using System;
using System.Windows.Forms;
using SistemaSeguros.DAL;

namespace SistemaSeguros.Forms
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            if (!ConexaoBD.TestarConexao(out string erro))
            {
                MessageBox.Show(
                    "Não foi possível ligar à base de dados MySQL.\n\n" + erro +
                    "\n\nVerifique a configuração em DAL\\ConexaoBD.cs.",
                    "Erro de Ligação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSegurados_Click(object sender, EventArgs e)
        {
            new FormSegurados().ShowDialog();
        }

        private void btnEmitirApolice_Click(object sender, EventArgs e)
        {
            new FormEmitirApolice().ShowDialog();
        }

        private void btnListarApolices_Click(object sender, EventArgs e)
        {
            new FormListaApolices().ShowDialog();
        }

        private void btnRegistarSinistro_Click(object sender, EventArgs e)
        {
            new FormRegistarSinistro().ShowDialog();
        }

        private void btnGerirSinistros_Click(object sender, EventArgs e)
        {
            new FormGerirSinistros().ShowDialog();
        }

        private void btnRenovacoes_Click(object sender, EventArgs e)
        {
            new FormRenovacoes().ShowDialog();
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            new FormRelatorioSinistros().ShowDialog();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormGerirSinistros fgs = new FormGerirSinistros();
            fgs.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormSegurados fsd = new FormSegurados();
            fsd.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormRenovacoes fr = new FormRenovacoes();
            fr.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormEmitirApolice fd = new FormEmitirApolice();
            fd.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormRelatorioSinistros f = new FormRelatorioSinistros();
            f.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormListaApolices li = new FormListaApolices();
            li.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
          this.Close();
        }
    }
}
