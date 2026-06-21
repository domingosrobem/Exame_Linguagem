namespace SistemaSeguros.Forms
{
    partial class FormRenovacoes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblDiasAntecedencia, lblMesesRenovacao, lblTotal;
        private System.Windows.Forms.NumericUpDown nudDiasAntecedencia, nudMesesRenovacao;
        private System.Windows.Forms.Button btnAtualizar, btnRenovarSelecionada, btnRenovarTodas, btnFechar;
        private System.Windows.Forms.DataGridView dgvApolices;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblDiasAntecedencia = new System.Windows.Forms.Label();
            this.nudDiasAntecedencia = new System.Windows.Forms.NumericUpDown();
            this.lblMesesRenovacao = new System.Windows.Forms.Label();
            this.nudMesesRenovacao = new System.Windows.Forms.NumericUpDown();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.dgvApolices = new System.Windows.Forms.DataGridView();
            this.btnRenovarSelecionada = new System.Windows.Forms.Button();
            this.btnRenovarTodas = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasAntecedencia)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMesesRenovacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApolices)).BeginInit();
            this.SuspendLayout();

            this.lblDiasAntecedencia.Text = "Apólices a expirar em (dias):";
            this.lblDiasAntecedencia.Location = new System.Drawing.Point(15, 18);
            this.lblDiasAntecedencia.AutoSize = true;

            this.nudDiasAntecedencia.Location = new System.Drawing.Point(210, 15);
            this.nudDiasAntecedencia.Size = new System.Drawing.Size(70, 23);
            this.nudDiasAntecedencia.Minimum = 1; this.nudDiasAntecedencia.Maximum = 365; this.nudDiasAntecedencia.Value = 30;

            this.lblMesesRenovacao.Text = "Meses a renovar:";
            this.lblMesesRenovacao.Location = new System.Drawing.Point(310, 18);
            this.lblMesesRenovacao.AutoSize = true;

            this.nudMesesRenovacao.Location = new System.Drawing.Point(430, 15);
            this.nudMesesRenovacao.Size = new System.Drawing.Size(60, 23);
            this.nudMesesRenovacao.Minimum = 1; this.nudMesesRenovacao.Maximum = 60; this.nudMesesRenovacao.Value = 12;

            this.btnAtualizar.Text = "Atualizar Lista";
            this.btnAtualizar.Location = new System.Drawing.Point(520, 14);
            this.btnAtualizar.Size = new System.Drawing.Size(110, 26);
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.lblTotal.Text = "Total de apólices a renovar: 0";
            this.lblTotal.Location = new System.Drawing.Point(15, 50);
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.dgvApolices.Location = new System.Drawing.Point(15, 80);
            this.dgvApolices.Size = new System.Drawing.Size(750, 320);
            this.dgvApolices.AllowUserToAddRows = false;
            this.dgvApolices.AllowUserToDeleteRows = false;
            this.dgvApolices.ReadOnly = true;
            this.dgvApolices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApolices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApolices.MultiSelect = false;

            this.btnRenovarSelecionada.Text = "Renovar Apólice Selecionada";
            this.btnRenovarSelecionada.Location = new System.Drawing.Point(15, 415);
            this.btnRenovarSelecionada.Size = new System.Drawing.Size(220, 32);
            this.btnRenovarSelecionada.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            this.btnRenovarSelecionada.ForeColor = System.Drawing.Color.White;
            this.btnRenovarSelecionada.Click += new System.EventHandler(this.btnRenovarSelecionada_Click);

            this.btnRenovarTodas.Text = "Renovar Todas (Lote)";
            this.btnRenovarTodas.Location = new System.Drawing.Point(250, 415);
            this.btnRenovarTodas.Size = new System.Drawing.Size(180, 32);
            this.btnRenovarTodas.BackColor = System.Drawing.Color.FromArgb(60, 140, 80);
            this.btnRenovarTodas.ForeColor = System.Drawing.Color.White;
            this.btnRenovarTodas.Click += new System.EventHandler(this.btnRenovarTodas_Click);

            this.btnFechar.Text = "Fechar";
            this.btnFechar.Location = new System.Drawing.Point(675, 415);
            this.btnFechar.Size = new System.Drawing.Size(90, 32);
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(782, 462);
            this.Controls.Add(this.lblDiasAntecedencia);
            this.Controls.Add(this.nudDiasAntecedencia);
            this.Controls.Add(this.lblMesesRenovacao);
            this.Controls.Add(this.nudMesesRenovacao);
            this.Controls.Add(this.btnAtualizar);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvApolices);
            this.Controls.Add(this.btnRenovarSelecionada);
            this.Controls.Add(this.btnRenovarTodas);
            this.Controls.Add(this.btnFechar);
            this.Name = "FormRenovacoes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Processar Renovações de Apólices";
            this.Load += new System.EventHandler(this.FormRenovacoes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudDiasAntecedencia)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMesesRenovacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApolices)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
