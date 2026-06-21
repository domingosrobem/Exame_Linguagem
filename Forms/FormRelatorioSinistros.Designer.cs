namespace SistemaSeguros.Forms
{
    partial class FormRelatorioSinistros
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.CheckBox chkFiltrarPeriodo;
        private System.Windows.Forms.Label lblInicio, lblFim, lblResumo, lblPorEstado;
        private System.Windows.Forms.DateTimePicker dtpInicio, dtpFim;
        private System.Windows.Forms.Button btnGerar, btnExportarPdf, btnFechar;
        private System.Windows.Forms.DataGridView dgvRelatorio;
        private System.Windows.Forms.TextBox txtPorEstado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.chkFiltrarPeriodo = new System.Windows.Forms.CheckBox();
            this.lblInicio = new System.Windows.Forms.Label();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFim = new System.Windows.Forms.Label();
            this.dtpFim = new System.Windows.Forms.DateTimePicker();
            this.btnGerar = new System.Windows.Forms.Button();
            this.btnExportarPdf = new System.Windows.Forms.Button();
            this.lblResumo = new System.Windows.Forms.Label();
            this.dgvRelatorio = new System.Windows.Forms.DataGridView();
            this.lblPorEstado = new System.Windows.Forms.Label();
            this.txtPorEstado = new System.Windows.Forms.TextBox();
            this.btnFechar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).BeginInit();
            this.SuspendLayout();

            this.chkFiltrarPeriodo.Text = "Filtrar por período";
            this.chkFiltrarPeriodo.Location = new System.Drawing.Point(15, 15);
            this.chkFiltrarPeriodo.AutoSize = true;
            this.chkFiltrarPeriodo.CheckedChanged += new System.EventHandler(this.chkFiltrarPeriodo_CheckedChanged);

            this.lblInicio.Text = "De:";
            this.lblInicio.Location = new System.Drawing.Point(150, 16);
            this.lblInicio.AutoSize = true;

            this.dtpInicio.Location = new System.Drawing.Point(180, 13);
            this.dtpInicio.Size = new System.Drawing.Size(130, 23);
            this.dtpInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInicio.Enabled = false;

            this.lblFim.Text = "Até:";
            this.lblFim.Location = new System.Drawing.Point(325, 16);
            this.lblFim.AutoSize = true;

            this.dtpFim.Location = new System.Drawing.Point(360, 13);
            this.dtpFim.Size = new System.Drawing.Size(130, 23);
            this.dtpFim.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFim.Enabled = false;

            this.btnGerar.Text = "Gerar Relatório";
            this.btnGerar.Location = new System.Drawing.Point(510, 11);
            this.btnGerar.Size = new System.Drawing.Size(120, 28);
            this.btnGerar.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            this.btnGerar.ForeColor = System.Drawing.Color.White;
            this.btnGerar.Click += new System.EventHandler(this.btnGerar_Click);

            this.btnExportarPdf.Text = "Exportar PDF";
            this.btnExportarPdf.Location = new System.Drawing.Point(640, 11);
            this.btnExportarPdf.Size = new System.Drawing.Size(120, 28);
            this.btnExportarPdf.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.btnExportarPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportarPdf.Click += new System.EventHandler(this.btnExportarPdf_Click);

            this.lblResumo.Text = "";
            this.lblResumo.Location = new System.Drawing.Point(15, 50);
            this.lblResumo.Size = new System.Drawing.Size(950, 25);
            this.lblResumo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            this.dgvRelatorio.Location = new System.Drawing.Point(15, 80);
            this.dgvRelatorio.Size = new System.Drawing.Size(770, 400);
            this.dgvRelatorio.AllowUserToAddRows = false;
            this.dgvRelatorio.AllowUserToDeleteRows = false;
            this.dgvRelatorio.ReadOnly = true;
            this.dgvRelatorio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvRelatorio.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.lblPorEstado.Text = "Sinistros por Estado:";
            this.lblPorEstado.Location = new System.Drawing.Point(800, 80);
            this.lblPorEstado.AutoSize = true;
            this.lblPorEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.txtPorEstado.Location = new System.Drawing.Point(800, 105);
            this.txtPorEstado.Size = new System.Drawing.Size(170, 375);
            this.txtPorEstado.Multiline = true;
            this.txtPorEstado.ReadOnly = true;
            this.txtPorEstado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.btnFechar.Text = "Fechar";
            this.btnFechar.Location = new System.Drawing.Point(880, 490);
            this.btnFechar.Size = new System.Drawing.Size(90, 30);
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(990, 530);
            this.Controls.Add(this.chkFiltrarPeriodo);
            this.Controls.Add(this.lblInicio);
            this.Controls.Add(this.dtpInicio);
            this.Controls.Add(this.lblFim);
            this.Controls.Add(this.dtpFim);
            this.Controls.Add(this.btnGerar);
            this.Controls.Add(this.btnExportarPdf);
            this.Controls.Add(this.lblResumo);
            this.Controls.Add(this.dgvRelatorio);
            this.Controls.Add(this.lblPorEstado);
            this.Controls.Add(this.txtPorEstado);
            this.Controls.Add(this.btnFechar);
            this.Name = "FormRelatorioSinistros";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Relatório de Sinistros";
            this.Load += new System.EventHandler(this.FormRelatorioSinistros_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRelatorio)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
