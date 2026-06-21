namespace SistemaSeguros.Forms
{
    partial class FormRegistarSinistro
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblApolice, lblInfoApolice, lblOcorrencia, lblDescricao, lblValorReclamado;
        private System.Windows.Forms.ComboBox cmbApolice;
        private System.Windows.Forms.DateTimePicker dtpOcorrencia;
        private System.Windows.Forms.TextBox txtDescricao, txtValorReclamado;
        private System.Windows.Forms.Button btnRegistar, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblApolice = new System.Windows.Forms.Label();
            this.cmbApolice = new System.Windows.Forms.ComboBox();
            this.lblInfoApolice = new System.Windows.Forms.Label();
            this.lblOcorrencia = new System.Windows.Forms.Label();
            this.dtpOcorrencia = new System.Windows.Forms.DateTimePicker();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.lblValorReclamado = new System.Windows.Forms.Label();
            this.txtValorReclamado = new System.Windows.Forms.TextBox();
            this.btnRegistar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblApolice.Text = "Apólice:"; this.lblApolice.Location = new System.Drawing.Point(15, 18); this.lblApolice.AutoSize = true;
            this.cmbApolice.Location = new System.Drawing.Point(110, 15); this.cmbApolice.Size = new System.Drawing.Size(220, 23);
            this.cmbApolice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbApolice.SelectedIndexChanged += new System.EventHandler(this.cmbApolice_SelectedIndexChanged);

            this.lblInfoApolice.Text = "";
            this.lblInfoApolice.Location = new System.Drawing.Point(15, 45);
            this.lblInfoApolice.Size = new System.Drawing.Size(480, 35);
            this.lblInfoApolice.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfoApolice.Font = new System.Drawing.Font("Segoe UI", 8.5F);

            this.lblOcorrencia.Text = "Data Ocorrência:"; this.lblOcorrencia.Location = new System.Drawing.Point(15, 90); this.lblOcorrencia.AutoSize = true;
            this.dtpOcorrencia.Location = new System.Drawing.Point(140, 87); this.dtpOcorrencia.Size = new System.Drawing.Size(150, 23);
            this.dtpOcorrencia.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.lblDescricao.Text = "Descrição:"; this.lblDescricao.Location = new System.Drawing.Point(15, 125); this.lblDescricao.AutoSize = true;
            this.txtDescricao.Location = new System.Drawing.Point(15, 145);
            this.txtDescricao.Size = new System.Drawing.Size(480, 80);
            this.txtDescricao.Multiline = true;
            this.txtDescricao.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.lblValorReclamado.Text = "Valor Reclamado (AOA):"; this.lblValorReclamado.Location = new System.Drawing.Point(15, 238); this.lblValorReclamado.AutoSize = true;
            this.txtValorReclamado.Location = new System.Drawing.Point(170, 235); this.txtValorReclamado.Size = new System.Drawing.Size(130, 23);

            this.btnRegistar.Text = "Registar Sinistro";
            this.btnRegistar.Location = new System.Drawing.Point(310, 275);
            this.btnRegistar.Size = new System.Drawing.Size(185, 32);
            this.btnRegistar.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            this.btnRegistar.ForeColor = System.Drawing.Color.White;
            this.btnRegistar.Click += new System.EventHandler(this.btnRegistar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(190, 275);
            this.btnCancelar.Size = new System.Drawing.Size(110, 32);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(512, 325);
            this.Controls.Add(this.lblApolice);
            this.Controls.Add(this.cmbApolice);
            this.Controls.Add(this.lblInfoApolice);
            this.Controls.Add(this.lblOcorrencia);
            this.Controls.Add(this.dtpOcorrencia);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.txtDescricao);
            this.Controls.Add(this.lblValorReclamado);
            this.Controls.Add(this.txtValorReclamado);
            this.Controls.Add(this.btnRegistar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormRegistarSinistro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registar Sinistro";
            this.Load += new System.EventHandler(this.FormRegistarSinistro_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
