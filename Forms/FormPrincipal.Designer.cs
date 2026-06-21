namespace SistemaSeguros.Forms
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            panelMenu = new System.Windows.Forms.Panel();
            button7 = new System.Windows.Forms.Button();
            button6 = new System.Windows.Forms.Button();
            button5 = new System.Windows.Forms.Button();
            button4 = new System.Windows.Forms.Button();
            button3 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            button1 = new System.Windows.Forms.Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            label1 = new System.Windows.Forms.Label();
            panelMenu.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitulo.ForeColor = System.Drawing.Color.FromArgb(25, 55, 100);
            lblTitulo.Location = new System.Drawing.Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(500, 45);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Gestão de Seguros";
            // 
            // panelMenu
            // 
            panelMenu.BackColor = System.Drawing.Color.Silver;
            panelMenu.Controls.Add(button7);
            panelMenu.Controls.Add(button6);
            panelMenu.Controls.Add(button5);
            panelMenu.Controls.Add(button4);
            panelMenu.Controls.Add(button3);
            panelMenu.Controls.Add(button2);
            panelMenu.Controls.Add(button1);
            panelMenu.Location = new System.Drawing.Point(12, 47);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new System.Drawing.Size(252, 477);
            panelMenu.TabIndex = 1;
            // 
            // button7
            // 
            button7.Location = new System.Drawing.Point(6, 376);
            button7.Name = "button7";
            button7.Size = new System.Drawing.Size(243, 55);
            button7.TabIndex = 6;
            button7.Text = "Sair";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.Location = new System.Drawing.Point(6, 315);
            button6.Name = "button6";
            button6.Size = new System.Drawing.Size(243, 55);
            button6.TabIndex = 5;
            button6.Text = "Listagem de Apolice";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.Location = new System.Drawing.Point(6, 254);
            button5.Name = "button5";
            button5.Size = new System.Drawing.Size(243, 55);
            button5.TabIndex = 4;
            button5.Text = "Relatorios Sinistros";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(6, 193);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(243, 55);
            button4.TabIndex = 3;
            button4.Text = "Apolice";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(6, 132);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(243, 55);
            button3.TabIndex = 2;
            button3.Text = "Renovações";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(9, 71);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(243, 55);
            button2.TabIndex = 1;
            button2.Text = "Segurado";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(6, 10);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(243, 55);
            button1.TabIndex = 0;
            button1.Text = "Sinistro";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = System.Drawing.Color.DarkGray;
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new System.Drawing.Point(282, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new System.Drawing.Size(492, 467);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Stencil", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            label1.Location = new System.Drawing.Point(201, 206);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(151, 25);
            label1.TabIndex = 0;
            label1.Text = "TELA INICIAL";
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(786, 545);
            Controls.Add(groupBox1);
            Controls.Add(lblTitulo);
            Controls.Add(panelMenu);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sistema de Gestão de Seguros";
            Load += FormPrincipal_Load;
            panelMenu.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigurarBotao(System.Windows.Forms.Button btn, string texto, int posicao)
        {
            btn.Text = texto;
            btn.Size = new System.Drawing.Size(360, 45);
            btn.Location = new System.Drawing.Point(0, posicao * 53);
            btn.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            btn.BackColor = System.Drawing.Color.FromArgb(45, 90, 150);
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
    }
}
