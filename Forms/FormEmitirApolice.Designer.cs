namespace SistemaSeguros.Forms
{
    partial class FormEmitirApolice
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblSegurado, lblTipoApolice, lblInicio, lblFim, lblCobertura, lblPremio;
        private System.Windows.Forms.ComboBox cmbSegurado, cmbTipoApolice;
        private System.Windows.Forms.DateTimePicker dtpInicio, dtpFim;
        private System.Windows.Forms.TextBox txtValorCobertura, txtPremioMensal;
        private System.Windows.Forms.Button btnCalcularPremio, btnEmitir, btnCancelar;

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
            lblSegurado = new System.Windows.Forms.Label();
            cmbSegurado = new System.Windows.Forms.ComboBox();
            lblTipoApolice = new System.Windows.Forms.Label();
            cmbTipoApolice = new System.Windows.Forms.ComboBox();
            lblInicio = new System.Windows.Forms.Label();
            dtpInicio = new System.Windows.Forms.DateTimePicker();
            lblFim = new System.Windows.Forms.Label();
            dtpFim = new System.Windows.Forms.DateTimePicker();
            lblCobertura = new System.Windows.Forms.Label();
            txtValorCobertura = new System.Windows.Forms.TextBox();
            lblPremio = new System.Windows.Forms.Label();
            txtPremioMensal = new System.Windows.Forms.TextBox();
            btnCalcularPremio = new System.Windows.Forms.Button();
            panelAutomovel = new System.Windows.Forms.Panel();
            lblMatricula = new System.Windows.Forms.Label();
            txtMatricula = new System.Windows.Forms.TextBox();
            lblMarca = new System.Windows.Forms.Label();
            txtMarca = new System.Windows.Forms.TextBox();
            lblModelo = new System.Windows.Forms.Label();
            txtModelo = new System.Windows.Forms.TextBox();
            lblAno = new System.Windows.Forms.Label();
            nudAno = new System.Windows.Forms.NumericUpDown();
            lblTipoCoberturaAuto = new System.Windows.Forms.Label();
            cmbTipoCoberturaAuto = new System.Windows.Forms.ComboBox();
            panelHabitacao = new System.Windows.Forms.Panel();
            lblMoradaImovel = new System.Windows.Forms.Label();
            txtMoradaImovel = new System.Windows.Forms.TextBox();
            lblTipoImovel = new System.Windows.Forms.Label();
            cmbTipoImovel = new System.Windows.Forms.ComboBox();
            lblAreaM2 = new System.Windows.Forms.Label();
            txtAreaM2 = new System.Windows.Forms.TextBox();
            lblValorImovel = new System.Windows.Forms.Label();
            txtValorImovel = new System.Windows.Forms.TextBox();
            panelSaude = new System.Windows.Forms.Panel();
            lblPlanoSaude = new System.Windows.Forms.Label();
            cmbPlanoSaude = new System.Windows.Forms.ComboBox();
            lblBeneficiarios = new System.Windows.Forms.Label();
            nudBeneficiarios = new System.Windows.Forms.NumericUpDown();
            chkDentaria = new System.Windows.Forms.CheckBox();
            btnEmitir = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            panelAutomovel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAno).BeginInit();
            panelHabitacao.SuspendLayout();
            panelSaude.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBeneficiarios).BeginInit();
            SuspendLayout();
            // 
            // lblSegurado
            // 
            lblSegurado.AutoSize = true;
            lblSegurado.Location = new System.Drawing.Point(15, 18);
            lblSegurado.Name = "lblSegurado";
            lblSegurado.Size = new System.Drawing.Size(60, 15);
            lblSegurado.TabIndex = 0;
            lblSegurado.Text = "Segurado:";
            // 
            // cmbSegurado
            // 
            cmbSegurado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSegurado.Location = new System.Drawing.Point(120, 15);
            cmbSegurado.Name = "cmbSegurado";
            cmbSegurado.Size = new System.Drawing.Size(280, 23);
            cmbSegurado.TabIndex = 1;
            // 
            // lblTipoApolice
            // 
            lblTipoApolice.AutoSize = true;
            lblTipoApolice.Location = new System.Drawing.Point(420, 18);
            lblTipoApolice.Name = "lblTipoApolice";
            lblTipoApolice.Size = new System.Drawing.Size(92, 15);
            lblTipoApolice.TabIndex = 2;
            lblTipoApolice.Text = "Tipo de Apólice:";
            // 
            // cmbTipoApolice
            // 
            cmbTipoApolice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTipoApolice.Items.AddRange(new object[] { "Automóvel", "Habitação", "Saúde" });
            cmbTipoApolice.Location = new System.Drawing.Point(530, 15);
            cmbTipoApolice.Name = "cmbTipoApolice";
            cmbTipoApolice.Size = new System.Drawing.Size(150, 23);
            cmbTipoApolice.TabIndex = 3;
            // 
            // lblInicio
            // 
            lblInicio.AutoSize = true;
            lblInicio.Location = new System.Drawing.Point(15, 52);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new System.Drawing.Size(66, 15);
            lblInicio.TabIndex = 4;
            lblInicio.Text = "Data Início:";
            // 
            // dtpInicio
            // 
            dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpInicio.Location = new System.Drawing.Point(120, 49);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new System.Drawing.Size(130, 23);
            dtpInicio.TabIndex = 5;
            // 
            // lblFim
            // 
            lblFim.AutoSize = true;
            lblFim.Location = new System.Drawing.Point(270, 52);
            lblFim.Name = "lblFim";
            lblFim.Size = new System.Drawing.Size(57, 15);
            lblFim.TabIndex = 6;
            lblFim.Text = "Data Fim:";
            // 
            // dtpFim
            // 
            dtpFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFim.Location = new System.Drawing.Point(340, 49);
            dtpFim.Name = "dtpFim";
            dtpFim.Size = new System.Drawing.Size(130, 23);
            dtpFim.TabIndex = 7;
            // 
            // lblCobertura
            // 
            lblCobertura.AutoSize = true;
            lblCobertura.Location = new System.Drawing.Point(15, 86);
            lblCobertura.Name = "lblCobertura";
            lblCobertura.Size = new System.Drawing.Size(128, 15);
            lblCobertura.TabIndex = 8;
            lblCobertura.Text = "Valor Cobertura (AOA):";
            // 
            // txtValorCobertura
            // 
            txtValorCobertura.Location = new System.Drawing.Point(160, 83);
            txtValorCobertura.Name = "txtValorCobertura";
            txtValorCobertura.Size = new System.Drawing.Size(120, 23);
            txtValorCobertura.TabIndex = 9;
            // 
            // lblPremio
            // 
            lblPremio.AutoSize = true;
            lblPremio.Location = new System.Drawing.Point(300, 86);
            lblPremio.Name = "lblPremio";
            lblPremio.Size = new System.Drawing.Size(125, 15);
            lblPremio.TabIndex = 10;
            lblPremio.Text = "Prémio Mensal (AOA):";
            // 
            // txtPremioMensal
            // 
            txtPremioMensal.Location = new System.Drawing.Point(440, 83);
            txtPremioMensal.Name = "txtPremioMensal";
            txtPremioMensal.Size = new System.Drawing.Size(100, 23);
            txtPremioMensal.TabIndex = 11;
            // 
            // btnCalcularPremio
            // 
            btnCalcularPremio.Location = new System.Drawing.Point(548, 82);
            btnCalcularPremio.Name = "btnCalcularPremio";
            btnCalcularPremio.Size = new System.Drawing.Size(80, 25);
            btnCalcularPremio.TabIndex = 12;
            btnCalcularPremio.Text = "Calcular";
            btnCalcularPremio.Click += btnCalcularPremio_Click;
            // 
            // panelAutomovel
            // 
            panelAutomovel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelAutomovel.Controls.Add(lblMatricula);
            panelAutomovel.Controls.Add(txtMatricula);
            panelAutomovel.Controls.Add(lblMarca);
            panelAutomovel.Controls.Add(txtMarca);
            panelAutomovel.Controls.Add(lblModelo);
            panelAutomovel.Controls.Add(txtModelo);
            panelAutomovel.Controls.Add(lblAno);
            panelAutomovel.Controls.Add(nudAno);
            panelAutomovel.Controls.Add(lblTipoCoberturaAuto);
            panelAutomovel.Controls.Add(cmbTipoCoberturaAuto);
            panelAutomovel.Location = new System.Drawing.Point(15, 120);
            panelAutomovel.Name = "panelAutomovel";
            panelAutomovel.Size = new System.Drawing.Size(660, 110);
            panelAutomovel.TabIndex = 13;
            // 
            // lblMatricula
            // 
            lblMatricula.AutoSize = true;
            lblMatricula.Location = new System.Drawing.Point(10, 12);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new System.Drawing.Size(60, 15);
            lblMatricula.TabIndex = 0;
            lblMatricula.Text = "Matrícula:";
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new System.Drawing.Point(90, 9);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new System.Drawing.Size(110, 23);
            txtMatricula.TabIndex = 1;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new System.Drawing.Point(220, 12);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new System.Drawing.Size(43, 15);
            lblMarca.TabIndex = 2;
            lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Location = new System.Drawing.Point(280, 9);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new System.Drawing.Size(110, 23);
            txtMarca.TabIndex = 3;
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Location = new System.Drawing.Point(410, 12);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new System.Drawing.Size(51, 15);
            lblModelo.TabIndex = 4;
            lblModelo.Text = "Modelo:";
            // 
            // txtModelo
            // 
            txtModelo.Location = new System.Drawing.Point(470, 9);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new System.Drawing.Size(110, 23);
            txtModelo.TabIndex = 5;
            // 
            // lblAno
            // 
            lblAno.AutoSize = true;
            lblAno.Location = new System.Drawing.Point(10, 50);
            lblAno.Name = "lblAno";
            lblAno.Size = new System.Drawing.Size(32, 15);
            lblAno.TabIndex = 6;
            lblAno.Text = "Ano:";
            // 
            // nudAno
            // 
            nudAno.Location = new System.Drawing.Point(90, 47);
            nudAno.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            nudAno.Minimum = new decimal(new int[] { 1980, 0, 0, 0 });
            nudAno.Name = "nudAno";
            nudAno.Size = new System.Drawing.Size(80, 23);
            nudAno.TabIndex = 7;
            nudAno.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // lblTipoCoberturaAuto
            // 
            lblTipoCoberturaAuto.AutoSize = true;
            lblTipoCoberturaAuto.Location = new System.Drawing.Point(220, 50);
            lblTipoCoberturaAuto.Name = "lblTipoCoberturaAuto";
            lblTipoCoberturaAuto.Size = new System.Drawing.Size(63, 15);
            lblTipoCoberturaAuto.TabIndex = 8;
            lblTipoCoberturaAuto.Text = "Cobertura:";
            // 
            // cmbTipoCoberturaAuto
            // 
            cmbTipoCoberturaAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTipoCoberturaAuto.Location = new System.Drawing.Point(300, 47);
            cmbTipoCoberturaAuto.Name = "cmbTipoCoberturaAuto";
            cmbTipoCoberturaAuto.Size = new System.Drawing.Size(200, 23);
            cmbTipoCoberturaAuto.TabIndex = 9;
            // 
            // panelHabitacao
            // 
            panelHabitacao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelHabitacao.Controls.Add(lblMoradaImovel);
            panelHabitacao.Controls.Add(txtMoradaImovel);
            panelHabitacao.Controls.Add(lblTipoImovel);
            panelHabitacao.Controls.Add(cmbTipoImovel);
            panelHabitacao.Controls.Add(lblAreaM2);
            panelHabitacao.Controls.Add(txtAreaM2);
            panelHabitacao.Controls.Add(lblValorImovel);
            panelHabitacao.Controls.Add(txtValorImovel);
            panelHabitacao.Location = new System.Drawing.Point(15, 120);
            panelHabitacao.Name = "panelHabitacao";
            panelHabitacao.Size = new System.Drawing.Size(660, 110);
            panelHabitacao.TabIndex = 14;
            panelHabitacao.Visible = false;
            // 
            // lblMoradaImovel
            // 
            lblMoradaImovel.AutoSize = true;
            lblMoradaImovel.Location = new System.Drawing.Point(10, 12);
            lblMoradaImovel.Name = "lblMoradaImovel";
            lblMoradaImovel.Size = new System.Drawing.Size(107, 15);
            lblMoradaImovel.TabIndex = 0;
            lblMoradaImovel.Text = "Morada do Imóvel:";
            // 
            // txtMoradaImovel
            // 
            txtMoradaImovel.Location = new System.Drawing.Point(140, 9);
            txtMoradaImovel.Name = "txtMoradaImovel";
            txtMoradaImovel.Size = new System.Drawing.Size(300, 23);
            txtMoradaImovel.TabIndex = 1;
            // 
            // lblTipoImovel
            // 
            lblTipoImovel.AutoSize = true;
            lblTipoImovel.Location = new System.Drawing.Point(460, 12);
            lblTipoImovel.Name = "lblTipoImovel";
            lblTipoImovel.Size = new System.Drawing.Size(33, 15);
            lblTipoImovel.TabIndex = 2;
            lblTipoImovel.Text = "Tipo:";
            // 
            // cmbTipoImovel
            // 
            cmbTipoImovel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbTipoImovel.Location = new System.Drawing.Point(500, 9);
            cmbTipoImovel.Name = "cmbTipoImovel";
            cmbTipoImovel.Size = new System.Drawing.Size(140, 23);
            cmbTipoImovel.TabIndex = 3;
            // 
            // lblAreaM2
            // 
            lblAreaM2.AutoSize = true;
            lblAreaM2.Location = new System.Drawing.Point(10, 50);
            lblAreaM2.Name = "lblAreaM2";
            lblAreaM2.Size = new System.Drawing.Size(60, 15);
            lblAreaM2.TabIndex = 4;
            lblAreaM2.Text = "Área (m²):";
            // 
            // txtAreaM2
            // 
            txtAreaM2.Location = new System.Drawing.Point(90, 47);
            txtAreaM2.Name = "txtAreaM2";
            txtAreaM2.Size = new System.Drawing.Size(100, 23);
            txtAreaM2.TabIndex = 5;
            // 
            // lblValorImovel
            // 
            lblValorImovel.AutoSize = true;
            lblValorImovel.Location = new System.Drawing.Point(220, 50);
            lblValorImovel.Name = "lblValorImovel";
            lblValorImovel.Size = new System.Drawing.Size(111, 15);
            lblValorImovel.TabIndex = 6;
            lblValorImovel.Text = "Valor Imóvel (AOA):";
            // 
            // txtValorImovel
            // 
            txtValorImovel.Location = new System.Drawing.Point(350, 47);
            txtValorImovel.Name = "txtValorImovel";
            txtValorImovel.Size = new System.Drawing.Size(130, 23);
            txtValorImovel.TabIndex = 7;
            // 
            // panelSaude
            // 
            panelSaude.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            panelSaude.Controls.Add(lblPlanoSaude);
            panelSaude.Controls.Add(cmbPlanoSaude);
            panelSaude.Controls.Add(lblBeneficiarios);
            panelSaude.Controls.Add(nudBeneficiarios);
            panelSaude.Controls.Add(chkDentaria);
            panelSaude.Location = new System.Drawing.Point(15, 120);
            panelSaude.Name = "panelSaude";
            panelSaude.Size = new System.Drawing.Size(660, 110);
            panelSaude.TabIndex = 15;
            panelSaude.Visible = false;
            // 
            // lblPlanoSaude
            // 
            lblPlanoSaude.AutoSize = true;
            lblPlanoSaude.Location = new System.Drawing.Point(10, 12);
            lblPlanoSaude.Name = "lblPlanoSaude";
            lblPlanoSaude.Size = new System.Drawing.Size(40, 15);
            lblPlanoSaude.TabIndex = 0;
            lblPlanoSaude.Text = "Plano:";
            // 
            // cmbPlanoSaude
            // 
            cmbPlanoSaude.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbPlanoSaude.Location = new System.Drawing.Point(90, 9);
            cmbPlanoSaude.Name = "cmbPlanoSaude";
            cmbPlanoSaude.Size = new System.Drawing.Size(150, 23);
            cmbPlanoSaude.TabIndex = 1;
            // 
            // lblBeneficiarios
            // 
            lblBeneficiarios.AutoSize = true;
            lblBeneficiarios.Location = new System.Drawing.Point(260, 12);
            lblBeneficiarios.Name = "lblBeneficiarios";
            lblBeneficiarios.Size = new System.Drawing.Size(94, 15);
            lblBeneficiarios.TabIndex = 2;
            lblBeneficiarios.Text = "Nº Beneficiários:";
            // 
            // nudBeneficiarios
            // 
            nudBeneficiarios.Location = new System.Drawing.Point(380, 9);
            nudBeneficiarios.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudBeneficiarios.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudBeneficiarios.Name = "nudBeneficiarios";
            nudBeneficiarios.Size = new System.Drawing.Size(70, 23);
            nudBeneficiarios.TabIndex = 3;
            nudBeneficiarios.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkDentaria
            // 
            chkDentaria.AutoSize = true;
            chkDentaria.Location = new System.Drawing.Point(10, 50);
            chkDentaria.Name = "chkDentaria";
            chkDentaria.Size = new System.Drawing.Size(155, 19);
            chkDentaria.TabIndex = 4;
            chkDentaria.Text = "Inclui cobertura dentária";
            // 
            // btnEmitir
            // 
            btnEmitir.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            btnEmitir.ForeColor = System.Drawing.Color.White;
            btnEmitir.Location = new System.Drawing.Point(500, 245);
            btnEmitir.Name = "btnEmitir";
            btnEmitir.Size = new System.Drawing.Size(170, 35);
            btnEmitir.TabIndex = 16;
            btnEmitir.Text = "Emitir Apólice";
            btnEmitir.UseVisualStyleBackColor = false;
            btnEmitir.Click += btnEmitir_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new System.Drawing.Point(380, 245);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new System.Drawing.Size(110, 35);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormEmitirApolice
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(694, 294);
            Controls.Add(lblSegurado);
            Controls.Add(cmbSegurado);
            Controls.Add(lblTipoApolice);
            Controls.Add(cmbTipoApolice);
            Controls.Add(lblInicio);
            Controls.Add(dtpInicio);
            Controls.Add(lblFim);
            Controls.Add(dtpFim);
            Controls.Add(lblCobertura);
            Controls.Add(txtValorCobertura);
            Controls.Add(lblPremio);
            Controls.Add(txtPremioMensal);
            Controls.Add(btnCalcularPremio);
            Controls.Add(panelAutomovel);
            Controls.Add(panelHabitacao);
            Controls.Add(panelSaude);
            Controls.Add(btnEmitir);
            Controls.Add(btnCancelar);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormEmitirApolice";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Emitir Nova Apólice";
            Load += FormEmitirApolice_Load;
            panelAutomovel.ResumeLayout(false);
            panelAutomovel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAno).EndInit();
            panelHabitacao.ResumeLayout(false);
            panelHabitacao.PerformLayout();
            panelSaude.ResumeLayout(false);
            panelSaude.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBeneficiarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
