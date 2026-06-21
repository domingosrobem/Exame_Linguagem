namespace SistemaSeguros.Forms
{
    partial class FormEditarApolice
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitulo, lblSeguradoInfo;
        private System.Windows.Forms.Label lblInicio, lblFim, lblCobertura, lblPremio, lblEstado;
        private System.Windows.Forms.DateTimePicker dtpInicio, dtpFim;
        private System.Windows.Forms.TextBox txtValorCobertura, txtPremioMensal;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnGuardar, btnCancelar;

        // Painel Automóvel
        private System.Windows.Forms.Panel panelAutomovel;
        private System.Windows.Forms.Label lblMatricula, lblMarca, lblModelo, lblAno, lblTipoCoberturaAuto;
        private System.Windows.Forms.TextBox txtMatricula, txtMarca, txtModelo;
        private System.Windows.Forms.NumericUpDown nudAno;
        private System.Windows.Forms.ComboBox cmbTipoCoberturaAuto;

        // Painel Habitação
        private System.Windows.Forms.Panel panelHabitacao;
        private System.Windows.Forms.Label lblMoradaImovel, lblTipoImovel, lblAreaM2, lblValorImovel;
        private System.Windows.Forms.TextBox txtMoradaImovel, txtAreaM2, txtValorImovel;
        private System.Windows.Forms.ComboBox cmbTipoImovel;

        // Painel Saúde
        private System.Windows.Forms.Panel panelSaude;
        private System.Windows.Forms.Label lblPlanoSaude, lblBeneficiarios;
        private System.Windows.Forms.ComboBox cmbPlanoSaude;
        private System.Windows.Forms.NumericUpDown nudBeneficiarios;
        private System.Windows.Forms.CheckBox chkDentaria;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSeguradoInfo = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFim = new System.Windows.Forms.Label();
            this.dtpFim = new System.Windows.Forms.DateTimePicker();
            this.lblCobertura = new System.Windows.Forms.Label();
            this.txtValorCobertura = new System.Windows.Forms.TextBox();
            this.lblPremio = new System.Windows.Forms.Label();
            this.txtPremioMensal = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();

            this.panelAutomovel = new System.Windows.Forms.Panel();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblAno = new System.Windows.Forms.Label();
            this.nudAno = new System.Windows.Forms.NumericUpDown();
            this.lblTipoCoberturaAuto = new System.Windows.Forms.Label();
            this.cmbTipoCoberturaAuto = new System.Windows.Forms.ComboBox();

            this.panelHabitacao = new System.Windows.Forms.Panel();
            this.lblMoradaImovel = new System.Windows.Forms.Label();
            this.txtMoradaImovel = new System.Windows.Forms.TextBox();
            this.lblTipoImovel = new System.Windows.Forms.Label();
            this.cmbTipoImovel = new System.Windows.Forms.ComboBox();
            this.lblAreaM2 = new System.Windows.Forms.Label();
            this.txtAreaM2 = new System.Windows.Forms.TextBox();
            this.lblValorImovel = new System.Windows.Forms.Label();
            this.txtValorImovel = new System.Windows.Forms.TextBox();

            this.panelSaude = new System.Windows.Forms.Panel();
            this.lblPlanoSaude = new System.Windows.Forms.Label();
            this.cmbPlanoSaude = new System.Windows.Forms.ComboBox();
            this.lblBeneficiarios = new System.Windows.Forms.Label();
            this.nudBeneficiarios = new System.Windows.Forms.NumericUpDown();
            this.chkDentaria = new System.Windows.Forms.CheckBox();

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudAno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeneficiarios)).BeginInit();
            this.SuspendLayout();

            // ---------------- Cabeçalho ----------------
            this.lblTitulo.Location = new System.Drawing.Point(15, 12);
            this.lblTitulo.Size = new System.Drawing.Size(620, 22);
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);

            this.lblSeguradoInfo.Location = new System.Drawing.Point(15, 34);
            this.lblSeguradoInfo.Size = new System.Drawing.Size(620, 20);
            this.lblSeguradoInfo.ForeColor = System.Drawing.Color.DimGray;

            // ---------------- Campos comuns ----------------
            this.lblInicio.Text = "Data Início:"; this.lblInicio.Location = new System.Drawing.Point(15, 65); this.lblInicio.AutoSize = true;
            this.dtpInicio.Location = new System.Drawing.Point(100, 62); this.dtpInicio.Size = new System.Drawing.Size(130, 23);
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblFim.Text = "Data Fim:"; this.lblFim.Location = new System.Drawing.Point(250, 65); this.lblFim.AutoSize = true;
            this.dtpFim.Location = new System.Drawing.Point(320, 62); this.dtpFim.Size = new System.Drawing.Size(130, 23);
            this.dtpFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblEstado.Text = "Estado:"; this.lblEstado.Location = new System.Drawing.Point(470, 65); this.lblEstado.AutoSize = true;
            this.cmbEstado.Location = new System.Drawing.Point(530, 62); this.cmbEstado.Size = new System.Drawing.Size(120, 23);
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblCobertura.Text = "Valor Cobertura (AOA):"; this.lblCobertura.Location = new System.Drawing.Point(15, 99); this.lblCobertura.AutoSize = true;
            this.txtValorCobertura.Location = new System.Drawing.Point(160, 96); this.txtValorCobertura.Size = new System.Drawing.Size(120, 23);

            this.lblPremio.Text = "Prémio Mensal (AOA):"; this.lblPremio.Location = new System.Drawing.Point(300, 99); this.lblPremio.AutoSize = true;
            this.txtPremioMensal.Location = new System.Drawing.Point(440, 96); this.txtPremioMensal.Size = new System.Drawing.Size(100, 23);

            // ---------------- Painel Automóvel ----------------
            this.panelAutomovel.Location = new System.Drawing.Point(15, 132);
            this.panelAutomovel.Size = new System.Drawing.Size(635, 110);
            this.panelAutomovel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelAutomovel.Visible = false;

            this.lblMatricula.Text = "Matrícula:"; this.lblMatricula.Location = new System.Drawing.Point(10, 12); this.lblMatricula.AutoSize = true;
            this.txtMatricula.Location = new System.Drawing.Point(90, 9); this.txtMatricula.Size = new System.Drawing.Size(110, 23);

            this.lblMarca.Text = "Marca:"; this.lblMarca.Location = new System.Drawing.Point(220, 12); this.lblMarca.AutoSize = true;
            this.txtMarca.Location = new System.Drawing.Point(280, 9); this.txtMarca.Size = new System.Drawing.Size(110, 23);

            this.lblModelo.Text = "Modelo:"; this.lblModelo.Location = new System.Drawing.Point(410, 12); this.lblModelo.AutoSize = true;
            this.txtModelo.Location = new System.Drawing.Point(470, 9); this.txtModelo.Size = new System.Drawing.Size(110, 23);

            this.lblAno.Text = "Ano:"; this.lblAno.Location = new System.Drawing.Point(10, 50); this.lblAno.AutoSize = true;
            this.nudAno.Location = new System.Drawing.Point(90, 47); this.nudAno.Size = new System.Drawing.Size(80, 23);
            this.nudAno.Minimum = 1980; this.nudAno.Maximum = 2030; this.nudAno.Value = 2024;

            this.lblTipoCoberturaAuto.Text = "Cobertura:"; this.lblTipoCoberturaAuto.Location = new System.Drawing.Point(220, 50); this.lblTipoCoberturaAuto.AutoSize = true;
            this.cmbTipoCoberturaAuto.Location = new System.Drawing.Point(300, 47); this.cmbTipoCoberturaAuto.Size = new System.Drawing.Size(200, 23);
            this.cmbTipoCoberturaAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.panelAutomovel.Controls.Add(this.lblMatricula);
            this.panelAutomovel.Controls.Add(this.txtMatricula);
            this.panelAutomovel.Controls.Add(this.lblMarca);
            this.panelAutomovel.Controls.Add(this.txtMarca);
            this.panelAutomovel.Controls.Add(this.lblModelo);
            this.panelAutomovel.Controls.Add(this.txtModelo);
            this.panelAutomovel.Controls.Add(this.lblAno);
            this.panelAutomovel.Controls.Add(this.nudAno);
            this.panelAutomovel.Controls.Add(this.lblTipoCoberturaAuto);
            this.panelAutomovel.Controls.Add(this.cmbTipoCoberturaAuto);

            // ---------------- Painel Habitação ----------------
            this.panelHabitacao.Location = new System.Drawing.Point(15, 132);
            this.panelHabitacao.Size = new System.Drawing.Size(635, 110);
            this.panelHabitacao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHabitacao.Visible = false;

            this.lblMoradaImovel.Text = "Morada do Imóvel:"; this.lblMoradaImovel.Location = new System.Drawing.Point(10, 12); this.lblMoradaImovel.AutoSize = true;
            this.txtMoradaImovel.Location = new System.Drawing.Point(140, 9); this.txtMoradaImovel.Size = new System.Drawing.Size(300, 23);

            this.lblTipoImovel.Text = "Tipo:"; this.lblTipoImovel.Location = new System.Drawing.Point(460, 12); this.lblTipoImovel.AutoSize = true;
            this.cmbTipoImovel.Location = new System.Drawing.Point(500, 9); this.cmbTipoImovel.Size = new System.Drawing.Size(125, 23);
            this.cmbTipoImovel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblAreaM2.Text = "Área (m²):"; this.lblAreaM2.Location = new System.Drawing.Point(10, 50); this.lblAreaM2.AutoSize = true;
            this.txtAreaM2.Location = new System.Drawing.Point(90, 47); this.txtAreaM2.Size = new System.Drawing.Size(100, 23);

            this.lblValorImovel.Text = "Valor Imóvel (AOA):"; this.lblValorImovel.Location = new System.Drawing.Point(220, 50); this.lblValorImovel.AutoSize = true;
            this.txtValorImovel.Location = new System.Drawing.Point(350, 47); this.txtValorImovel.Size = new System.Drawing.Size(130, 23);

            this.panelHabitacao.Controls.Add(this.lblMoradaImovel);
            this.panelHabitacao.Controls.Add(this.txtMoradaImovel);
            this.panelHabitacao.Controls.Add(this.lblTipoImovel);
            this.panelHabitacao.Controls.Add(this.cmbTipoImovel);
            this.panelHabitacao.Controls.Add(this.lblAreaM2);
            this.panelHabitacao.Controls.Add(this.txtAreaM2);
            this.panelHabitacao.Controls.Add(this.lblValorImovel);
            this.panelHabitacao.Controls.Add(this.txtValorImovel);

            // ---------------- Painel Saúde ----------------
            this.panelSaude.Location = new System.Drawing.Point(15, 132);
            this.panelSaude.Size = new System.Drawing.Size(635, 110);
            this.panelSaude.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSaude.Visible = false;

            this.lblPlanoSaude.Text = "Plano:"; this.lblPlanoSaude.Location = new System.Drawing.Point(10, 12); this.lblPlanoSaude.AutoSize = true;
            this.cmbPlanoSaude.Location = new System.Drawing.Point(90, 9); this.cmbPlanoSaude.Size = new System.Drawing.Size(150, 23);
            this.cmbPlanoSaude.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblBeneficiarios.Text = "Nº Beneficiários:"; this.lblBeneficiarios.Location = new System.Drawing.Point(260, 12); this.lblBeneficiarios.AutoSize = true;
            this.nudBeneficiarios.Location = new System.Drawing.Point(380, 9); this.nudBeneficiarios.Size = new System.Drawing.Size(70, 23);
            this.nudBeneficiarios.Minimum = 1; this.nudBeneficiarios.Maximum = 20; this.nudBeneficiarios.Value = 1;

            this.chkDentaria.Text = "Inclui cobertura dentária";
            this.chkDentaria.Location = new System.Drawing.Point(10, 50); this.chkDentaria.AutoSize = true;

            this.panelSaude.Controls.Add(this.lblPlanoSaude);
            this.panelSaude.Controls.Add(this.cmbPlanoSaude);
            this.panelSaude.Controls.Add(this.lblBeneficiarios);
            this.panelSaude.Controls.Add(this.nudBeneficiarios);
            this.panelSaude.Controls.Add(this.chkDentaria);

            // ---------------- Botões finais ----------------
            this.btnGuardar.Text = "Guardar Alterações";
            this.btnGuardar.Location = new System.Drawing.Point(475, 258);
            this.btnGuardar.Size = new System.Drawing.Size(175, 35);
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(360, 258);
            this.btnCancelar.Size = new System.Drawing.Size(110, 35);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // ---------------- Form ----------------
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(665, 310);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblSeguradoInfo);
            this.Controls.Add(this.lblInicio);
            this.Controls.Add(this.dtpInicio);
            this.Controls.Add(this.lblFim);
            this.Controls.Add(this.dtpFim);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.lblCobertura);
            this.Controls.Add(this.txtValorCobertura);
            this.Controls.Add(this.lblPremio);
            this.Controls.Add(this.txtPremioMensal);
            this.Controls.Add(this.panelAutomovel);
            this.Controls.Add(this.panelHabitacao);
            this.Controls.Add(this.panelSaude);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormEditarApolice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Editar Apólice";
            this.Load += new System.EventHandler(this.FormEditarApolice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudAno)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBeneficiarios)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
