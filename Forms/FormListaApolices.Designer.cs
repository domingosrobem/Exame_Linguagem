namespace SistemaSeguros.Forms
{
    partial class FormListaApolices
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.ComboBox cmbFiltroTipo;
        private System.Windows.Forms.DataGridView dgvApolices;
        private System.Windows.Forms.Button btnEditar, btnEliminar, btnCancelarApolice, btnExportarPdf, btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblFiltro = new System.Windows.Forms.Label();
            this.cmbFiltroTipo = new System.Windows.Forms.ComboBox();
            this.dgvApolices = new System.Windows.Forms.DataGridView();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelarApolice = new System.Windows.Forms.Button();
            this.btnExportarPdf = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApolices)).BeginInit();
            this.SuspendLayout();

            this.lblFiltro.Text = "Filtrar por tipo:";
            this.lblFiltro.Location = new System.Drawing.Point(15, 15);
            this.lblFiltro.AutoSize = true;

            this.cmbFiltroTipo.Location = new System.Drawing.Point(120, 12);
            this.cmbFiltroTipo.Size = new System.Drawing.Size(180, 23);
            this.cmbFiltroTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroTipo.Items.AddRange(new object[] { "Todos", "Automóvel", "Habitação", "Saúde" });
            this.cmbFiltroTipo.SelectedIndex = 0;
            this.cmbFiltroTipo.SelectedIndexChanged += new System.EventHandler(this.cmbFiltroTipo_SelectedIndexChanged);

            this.dgvApolices.Location = new System.Drawing.Point(15, 50);
            this.dgvApolices.Size = new System.Drawing.Size(860, 410);
            this.dgvApolices.AllowUserToAddRows = false;
            this.dgvApolices.AllowUserToDeleteRows = false;
            this.dgvApolices.ReadOnly = true;
            this.dgvApolices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvApolices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvApolices.MultiSelect = false;
            this.dgvApolices.DoubleClick += new System.EventHandler(this.btnEditar_Click);

            this.btnEditar.Text = "Editar";
            this.btnEditar.Location = new System.Drawing.Point(15, 472);
            this.btnEditar.Size = new System.Drawing.Size(100, 32);
            this.btnEditar.BackColor = System.Drawing.Color.FromArgb(210, 160, 40);
            this.btnEditar.ForeColor = System.Drawing.Color.White;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(125, 472);
            this.btnEliminar.Size = new System.Drawing.Size(100, 32);
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnCancelarApolice.Text = "Cancelar Apólice";
            this.btnCancelarApolice.Location = new System.Drawing.Point(235, 472);
            this.btnCancelarApolice.Size = new System.Drawing.Size(140, 32);
            this.btnCancelarApolice.BackColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.btnCancelarApolice.ForeColor = System.Drawing.Color.White;
            this.btnCancelarApolice.Click += new System.EventHandler(this.btnCancelarApolice_Click);

            this.btnExportarPdf.Text = "Exportar PDF";
            this.btnExportarPdf.Location = new System.Drawing.Point(660, 472);
            this.btnExportarPdf.Size = new System.Drawing.Size(125, 32);
            this.btnExportarPdf.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            this.btnExportarPdf.ForeColor = System.Drawing.Color.White;
            this.btnExportarPdf.Click += new System.EventHandler(this.btnExportarPdf_Click);

            this.btnFechar.Text = "Fechar";
            this.btnFechar.Location = new System.Drawing.Point(785, 472);
            this.btnFechar.Size = new System.Drawing.Size(90, 32);
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(890, 518);
            this.Controls.Add(this.lblFiltro);
            this.Controls.Add(this.cmbFiltroTipo);
            this.Controls.Add(this.dgvApolices);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnCancelarApolice);
            this.Controls.Add(this.btnExportarPdf);
            this.Controls.Add(this.btnFechar);
            this.Name = "FormListaApolices";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Consultar Apólices";
            this.Load += new System.EventHandler(this.FormListaApolices_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvApolices)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
