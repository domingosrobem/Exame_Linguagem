namespace SistemaSeguros.Forms
{
    partial class FormSegurados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox grpDados;
        private System.Windows.Forms.Label lblNome, lblNif, lblNascimento, lblMorada, lblTelefone, lblEmail, lblPesquisa;
        private System.Windows.Forms.TextBox txtNome, txtNif, txtMorada, txtTelefone, txtEmail, txtPesquisa;
        private System.Windows.Forms.DateTimePicker dtpNascimento;
        private System.Windows.Forms.Button btnNovo, btnGuardar, btnCancelarEdicao, btnFechar;
        private System.Windows.Forms.Button btnEditar, btnEliminar;
        private System.Windows.Forms.DataGridView dgvSegurados;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpDados = new System.Windows.Forms.GroupBox();
            lblNome = new System.Windows.Forms.Label();
            txtNome = new System.Windows.Forms.TextBox();
            lblNif = new System.Windows.Forms.Label();
            txtNif = new System.Windows.Forms.TextBox();
            lblNascimento = new System.Windows.Forms.Label();
            dtpNascimento = new System.Windows.Forms.DateTimePicker();
            lblMorada = new System.Windows.Forms.Label();
            txtMorada = new System.Windows.Forms.TextBox();
            lblTelefone = new System.Windows.Forms.Label();
            txtTelefone = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            btnNovo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            btnCancelarEdicao = new System.Windows.Forms.Button();
            lblPesquisa = new System.Windows.Forms.Label();
            txtPesquisa = new System.Windows.Forms.TextBox();
            dgvSegurados = new System.Windows.Forms.DataGridView();
            btnEditar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            btnFechar = new System.Windows.Forms.Button();
            grpDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSegurados).BeginInit();
            SuspendLayout();
            // 
            // grpDados
            // 
            grpDados.Controls.Add(lblNome);
            grpDados.Controls.Add(txtNome);
            grpDados.Controls.Add(lblNif);
            grpDados.Controls.Add(txtNif);
            grpDados.Controls.Add(lblNascimento);
            grpDados.Controls.Add(dtpNascimento);
            grpDados.Controls.Add(lblMorada);
            grpDados.Controls.Add(txtMorada);
            grpDados.Controls.Add(lblTelefone);
            grpDados.Controls.Add(txtTelefone);
            grpDados.Controls.Add(lblEmail);
            grpDados.Controls.Add(txtEmail);
            grpDados.Controls.Add(btnNovo);
            grpDados.Controls.Add(btnGuardar);
            grpDados.Controls.Add(btnCancelarEdicao);
            grpDados.Location = new System.Drawing.Point(12, 12);
            grpDados.Name = "grpDados";
            grpDados.Size = new System.Drawing.Size(760, 150);
            grpDados.TabIndex = 0;
            grpDados.TabStop = false;
            grpDados.Text = "Dados do Segurado";
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new System.Drawing.Point(15, 30);
            lblNome.Name = "lblNome";
            lblNome.Size = new System.Drawing.Size(43, 15);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            txtNome.Location = new System.Drawing.Point(110, 27);
            txtNome.Name = "txtNome";
            txtNome.Size = new System.Drawing.Size(220, 23);
            txtNome.TabIndex = 1;
            // 
            // lblNif
            // 
            lblNif.AutoSize = true;
            lblNif.Location = new System.Drawing.Point(350, 30);
            lblNif.Name = "lblNif";
            lblNif.Size = new System.Drawing.Size(28, 15);
            lblNif.TabIndex = 2;
            lblNif.Text = "NIF:";
            // 
            // txtNif
            // 
            txtNif.Location = new System.Drawing.Point(420, 27);
            txtNif.Name = "txtNif";
            txtNif.Size = new System.Drawing.Size(150, 23);
            txtNif.TabIndex = 3;
            // 
            // lblNascimento
            // 
            lblNascimento.AutoSize = true;
            lblNascimento.Location = new System.Drawing.Point(590, 30);
            lblNascimento.Name = "lblNascimento";
            lblNascimento.Size = new System.Drawing.Size(66, 15);
            lblNascimento.TabIndex = 4;
            lblNascimento.Text = "Data Nasc.:";
            // 
            // dtpNascimento
            // 
            dtpNascimento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNascimento.Location = new System.Drawing.Point(665, 27);
            dtpNascimento.Name = "dtpNascimento";
            dtpNascimento.Size = new System.Drawing.Size(85, 23);
            dtpNascimento.TabIndex = 5;
            // 
            // lblMorada
            // 
            lblMorada.AutoSize = true;
            lblMorada.Location = new System.Drawing.Point(15, 65);
            lblMorada.Name = "lblMorada";
            lblMorada.Size = new System.Drawing.Size(51, 15);
            lblMorada.TabIndex = 6;
            lblMorada.Text = "Morada:";
            // 
            // txtMorada
            // 
            txtMorada.Location = new System.Drawing.Point(110, 62);
            txtMorada.Name = "txtMorada";
            txtMorada.Size = new System.Drawing.Size(330, 23);
            txtMorada.TabIndex = 7;
            // 
            // lblTelefone
            // 
            lblTelefone.AutoSize = true;
            lblTelefone.Location = new System.Drawing.Point(460, 65);
            lblTelefone.Name = "lblTelefone";
            lblTelefone.Size = new System.Drawing.Size(54, 15);
            lblTelefone.TabIndex = 8;
            lblTelefone.Text = "Telefone:";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new System.Drawing.Point(530, 62);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new System.Drawing.Size(130, 23);
            txtTelefone.TabIndex = 9;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new System.Drawing.Point(15, 100);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(39, 15);
            lblEmail.TabIndex = 10;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(110, 97);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(330, 23);
            txtEmail.TabIndex = 11;
            // 
            // btnNovo
            // 
            btnNovo.Location = new System.Drawing.Point(450, 100);
            btnNovo.Name = "btnNovo";
            btnNovo.Size = new System.Drawing.Size(80, 30);
            btnNovo.TabIndex = 12;
            btnNovo.Text = "Novo";
            btnNovo.Click += btnNovo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(630, 100);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(110, 30);
            btnGuardar.TabIndex = 13;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelarEdicao
            // 
            btnCancelarEdicao.Location = new System.Drawing.Point(540, 100);
            btnCancelarEdicao.Name = "btnCancelarEdicao";
            btnCancelarEdicao.Size = new System.Drawing.Size(85, 30);
            btnCancelarEdicao.TabIndex = 14;
            btnCancelarEdicao.Text = "Cancelar";
            btnCancelarEdicao.Visible = false;
            btnCancelarEdicao.Click += btnCancelarEdicao_Click;
            // 
            // lblPesquisa
            // 
            lblPesquisa.AutoSize = true;
            lblPesquisa.Location = new System.Drawing.Point(15, 172);
            lblPesquisa.Name = "lblPesquisa";
            lblPesquisa.Size = new System.Drawing.Size(131, 15);
            lblPesquisa.TabIndex = 1;
            lblPesquisa.Text = "Pesquisar (nome / NIF):";
            // 
            // txtPesquisa
            // 
            txtPesquisa.Location = new System.Drawing.Point(170, 169);
            txtPesquisa.Name = "txtPesquisa";
            txtPesquisa.Size = new System.Drawing.Size(250, 23);
            txtPesquisa.TabIndex = 2;
            txtPesquisa.TextChanged += txtPesquisa_TextChanged;
            // 
            // dgvSegurados
            // 
            dgvSegurados.AllowUserToAddRows = false;
            dgvSegurados.AllowUserToDeleteRows = false;
            dgvSegurados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvSegurados.Location = new System.Drawing.Point(15, 205);
            dgvSegurados.Name = "dgvSegurados";
            dgvSegurados.ReadOnly = true;
            dgvSegurados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvSegurados.Size = new System.Drawing.Size(757, 300);
            dgvSegurados.TabIndex = 3;
            dgvSegurados.DoubleClick += btnEditar_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = System.Drawing.Color.FromArgb(210, 160, 40);
            btnEditar.ForeColor = System.Drawing.Color.White;
            btnEditar.Location = new System.Drawing.Point(15, 515);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new System.Drawing.Size(150, 32);
            btnEditar.TabIndex = 4;
            btnEditar.Text = "Editar Selecionado";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            btnEliminar.ForeColor = System.Drawing.Color.White;
            btnEliminar.Location = new System.Drawing.Point(175, 515);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(160, 32);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar Selecionado";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnFechar
            // 
            btnFechar.Location = new System.Drawing.Point(677, 529);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new System.Drawing.Size(90, 32);
            btnFechar.TabIndex = 6;
            btnFechar.Text = "Fechar";
            btnFechar.Click += btnFechar_Click;
            // 
            // FormSegurados
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(786, 589);
            Controls.Add(grpDados);
            Controls.Add(lblPesquisa);
            Controls.Add(txtPesquisa);
            Controls.Add(dgvSegurados);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnFechar);
            Name = "FormSegurados";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Gestão de Segurados";
            Load += FormSegurados_Load;
            grpDados.ResumeLayout(false);
            grpDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSegurados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
