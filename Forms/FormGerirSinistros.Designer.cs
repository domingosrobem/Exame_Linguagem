namespace SistemaSeguros.Forms
{
    partial class FormGerirSinistros
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvSinistros;
        private System.Windows.Forms.GroupBox grpDetalhe;
        private System.Windows.Forms.Label lblApoliceInfo, lblPercentagemFranquia, lblResultadoIndemnizacao;
        private System.Windows.Forms.TextBox txtPercentagemFranquia;
        private System.Windows.Forms.Button btnCalcularIndemnizacao, btnAprovar, btnRejeitar, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvSinistros = new System.Windows.Forms.DataGridView();
            grpDetalhe = new System.Windows.Forms.GroupBox();
            lblApoliceInfo = new System.Windows.Forms.Label();
            lblPercentagemFranquia = new System.Windows.Forms.Label();
            txtPercentagemFranquia = new System.Windows.Forms.TextBox();
            btnCalcularIndemnizacao = new System.Windows.Forms.Button();
            btnAprovar = new System.Windows.Forms.Button();
            btnRejeitar = new System.Windows.Forms.Button();
            lblResultadoIndemnizacao = new System.Windows.Forms.Label();
            btnFechar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinistros).BeginInit();
            grpDetalhe.SuspendLayout();
            SuspendLayout();
            // 
            // dgvSinistros
            // 
            dgvSinistros.AllowUserToAddRows = false;
            dgvSinistros.AllowUserToDeleteRows = false;
            dgvSinistros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinistros.Location = new System.Drawing.Point(15, 15);
            dgvSinistros.MultiSelect = false;
            dgvSinistros.Name = "dgvSinistros";
            dgvSinistros.ReadOnly = true;
            dgvSinistros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSinistros.Size = new System.Drawing.Size(860, 260);
            dgvSinistros.TabIndex = 0;
            dgvSinistros.SelectionChanged += dgvSinistros_SelectionChanged;
            // 
            // grpDetalhe
            // 
            grpDetalhe.Controls.Add(lblApoliceInfo);
            grpDetalhe.Controls.Add(lblPercentagemFranquia);
            grpDetalhe.Controls.Add(txtPercentagemFranquia);
            grpDetalhe.Controls.Add(btnCalcularIndemnizacao);
            grpDetalhe.Controls.Add(btnAprovar);
            grpDetalhe.Controls.Add(btnRejeitar);
            grpDetalhe.Controls.Add(lblResultadoIndemnizacao);
            grpDetalhe.Location = new System.Drawing.Point(15, 290);
            grpDetalhe.Name = "grpDetalhe";
            grpDetalhe.Size = new System.Drawing.Size(860, 167);
            grpDetalhe.TabIndex = 1;
            grpDetalhe.TabStop = false;
            grpDetalhe.Text = "Processamento do Sinistro Selecionado";
            // 
            // lblApoliceInfo
            // 
            lblApoliceInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblApoliceInfo.Location = new System.Drawing.Point(15, 28);
            lblApoliceInfo.Name = "lblApoliceInfo";
            lblApoliceInfo.Size = new System.Drawing.Size(800, 25);
            lblApoliceInfo.TabIndex = 0;
            // 
            // lblPercentagemFranquia
            // 
            lblPercentagemFranquia.AutoSize = true;
            lblPercentagemFranquia.Location = new System.Drawing.Point(15, 65);
            lblPercentagemFranquia.Name = "lblPercentagemFranquia";
            lblPercentagemFranquia.Size = new System.Drawing.Size(77, 15);
            lblPercentagemFranquia.TabIndex = 1;
            lblPercentagemFranquia.Text = "Franquia (%):";
            // 
            // txtPercentagemFranquia
            // 
            txtPercentagemFranquia.Location = new System.Drawing.Point(110, 62);
            txtPercentagemFranquia.Name = "txtPercentagemFranquia";
            txtPercentagemFranquia.Size = new System.Drawing.Size(60, 23);
            txtPercentagemFranquia.TabIndex = 2;
            txtPercentagemFranquia.Text = "0";
            // 
            // btnCalcularIndemnizacao
            // 
            btnCalcularIndemnizacao.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            btnCalcularIndemnizacao.ForeColor = System.Drawing.Color.White;
            btnCalcularIndemnizacao.Location = new System.Drawing.Point(190, 60);
            btnCalcularIndemnizacao.Name = "btnCalcularIndemnizacao";
            btnCalcularIndemnizacao.Size = new System.Drawing.Size(180, 28);
            btnCalcularIndemnizacao.TabIndex = 3;
            btnCalcularIndemnizacao.Text = "Calcular Indemnização";
            btnCalcularIndemnizacao.UseVisualStyleBackColor = false;
            btnCalcularIndemnizacao.Click += btnCalcularIndemnizacao_Click;
            // 
            // btnAprovar
            // 
            btnAprovar.BackColor = System.Drawing.Color.FromArgb(60, 140, 80);
            btnAprovar.ForeColor = System.Drawing.Color.White;
            btnAprovar.Location = new System.Drawing.Point(390, 60);
            btnAprovar.Name = "btnAprovar";
            btnAprovar.Size = new System.Drawing.Size(140, 28);
            btnAprovar.TabIndex = 4;
            btnAprovar.Text = "Aprovar Sinistro";
            btnAprovar.UseVisualStyleBackColor = false;
            btnAprovar.Click += btnAprovar_Click;
            // 
            // btnRejeitar
            // 
            btnRejeitar.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            btnRejeitar.ForeColor = System.Drawing.Color.White;
            btnRejeitar.Location = new System.Drawing.Point(540, 60);
            btnRejeitar.Name = "btnRejeitar";
            btnRejeitar.Size = new System.Drawing.Size(140, 28);
            btnRejeitar.TabIndex = 5;
            btnRejeitar.Text = "Rejeitar Sinistro";
            btnRejeitar.UseVisualStyleBackColor = false;
            btnRejeitar.Click += btnRejeitar_Click;
            // 
            // lblResultadoIndemnizacao
            // 
            lblResultadoIndemnizacao.Location = new System.Drawing.Point(15, 100);
            lblResultadoIndemnizacao.Name = "lblResultadoIndemnizacao";
            lblResultadoIndemnizacao.Size = new System.Drawing.Size(800, 51);
            lblResultadoIndemnizacao.TabIndex = 6;
            // 
            // btnFechar
            // 
            btnFechar.Location = new System.Drawing.Point(785, 480);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new System.Drawing.Size(90, 30);
            btnFechar.TabIndex = 2;
            btnFechar.Text = "Fechar";
            btnFechar.Click += btnFechar_Click;
            // 
            // FormGerirSinistros
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(890, 517);
            Controls.Add(dgvSinistros);
            Controls.Add(grpDetalhe);
            Controls.Add(btnFechar);
            Name = "FormGerirSinistros";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Gerir Sinistros e Indemnizações";
            Load += FormGerirSinistros_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSinistros).EndInit();
            grpDetalhe.ResumeLayout(false);
            grpDetalhe.PerformLayout();
            ResumeLayout(false);
        }
    }
}
