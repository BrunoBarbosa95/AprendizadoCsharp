namespace Client_Base
{
    partial class Listar_Funcionario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel3 = new System.Windows.Forms.Panel();
            this.INICIO = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ID = new System.Windows.Forms.TextBox();
            this.LOGIN = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.Alterar_senha = new System.Windows.Forms.Button();
            this.NIVEL_ACESSO = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Salvar = new System.Windows.Forms.Button();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.panel3.Controls.Add(this.INICIO);
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1070, 63);
            this.panel3.TabIndex = 8;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint);
            // 
            // INICIO
            // 
            this.INICIO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.INICIO.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INICIO.Location = new System.Drawing.Point(980, 24);
            this.INICIO.Name = "INICIO";
            this.INICIO.Size = new System.Drawing.Size(75, 23);
            this.INICIO.TabIndex = 5;
            this.INICIO.Text = "Início";
            this.INICIO.UseVisualStyleBackColor = true;
            this.INICIO.Click += new System.EventHandler(this.INICIO_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Client_Base.Properties.Resources.CB__2__Photoroom;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(67, 63);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.MaximumSize = new System.Drawing.Size(1068, 749);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1068, 423);
            this.panel1.TabIndex = 22;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.ID);
            this.groupBox1.Controls.Add(this.LOGIN);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.Alterar_senha);
            this.groupBox1.Controls.Add(this.NIVEL_ACESSO);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.Salvar);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 98);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1043, 181);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dados do Usuário";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(963, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(20, 16);
            this.label1.TabIndex = 35;
            this.label1.Text = "ID";
            // 
            // ID
            // 
            this.ID.Location = new System.Drawing.Point(988, 31);
            this.ID.Name = "ID";
            this.ID.Size = new System.Drawing.Size(40, 22);
            this.ID.TabIndex = 34;
            this.ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // LOGIN
            // 
            this.LOGIN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.LOGIN.Location = new System.Drawing.Point(333, 33);
            this.LOGIN.Name = "LOGIN";
            this.LOGIN.Size = new System.Drawing.Size(142, 22);
            this.LOGIN.TabIndex = 33;
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(252, 36);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 19);
            this.label8.TabIndex = 25;
            this.label8.Text = "Usuário:";
            // 
            // Alterar_senha
            // 
            this.Alterar_senha.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Alterar_senha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Alterar_senha.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Alterar_senha.ForeColor = System.Drawing.Color.White;
            this.Alterar_senha.Location = new System.Drawing.Point(927, 120);
            this.Alterar_senha.Name = "Alterar_senha";
            this.Alterar_senha.Size = new System.Drawing.Size(101, 30);
            this.Alterar_senha.TabIndex = 32;
            this.Alterar_senha.Text = "Alterar senha";
            this.Alterar_senha.UseVisualStyleBackColor = false;
            this.Alterar_senha.Click += new System.EventHandler(this.Alterar_senha_Click);
            // 
            // NIVEL_ACESSO
            // 
            this.NIVEL_ACESSO.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.NIVEL_ACESSO.FormattingEnabled = true;
            this.NIVEL_ACESSO.Items.AddRange(new object[] {
            "Administrador",
            "Operacional"});
            this.NIVEL_ACESSO.Location = new System.Drawing.Point(663, 31);
            this.NIVEL_ACESSO.Name = "NIVEL_ACESSO";
            this.NIVEL_ACESSO.Size = new System.Drawing.Size(121, 24);
            this.NIVEL_ACESSO.TabIndex = 31;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(522, 36);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 19);
            this.label7.TabIndex = 22;
            this.label7.Text = "Nível de acesso:";
            // 
            // Salvar
            // 
            this.Salvar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Salvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Salvar.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Salvar.ForeColor = System.Drawing.Color.White;
            this.Salvar.Location = new System.Drawing.Point(434, 120);
            this.Salvar.Name = "Salvar";
            this.Salvar.Size = new System.Drawing.Size(163, 30);
            this.Salvar.TabIndex = 22;
            this.Salvar.Text = "Salvar";
            this.Salvar.UseVisualStyleBackColor = false;
            this.Salvar.Click += new System.EventHandler(this.Salvar_Click);
            // 
            // Listar_Funcionario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1068, 423);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.MaximumSize = new System.Drawing.Size(1084, 462);
            this.MinimumSize = new System.Drawing.Size(1084, 462);
            this.Name = "Listar_Funcionario";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button Salvar;
        private System.Windows.Forms.Button INICIO;
        private System.Windows.Forms.ComboBox NIVEL_ACESSO;
        private System.Windows.Forms.Button Alterar_senha;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox LOGIN;
        private System.Windows.Forms.TextBox ID;
        private System.Windows.Forms.Label label1;
    }
}