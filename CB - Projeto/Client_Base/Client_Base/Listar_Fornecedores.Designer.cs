namespace Client_Base
{
    partial class Listar_Fornecedores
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.EMAIL = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.TELEFONE_2 = new System.Windows.Forms.MaskedTextBox();
            this.TELEFONE_1 = new System.Windows.Forms.MaskedTextBox();
            this.CNPJ = new System.Windows.Forms.TextBox();
            this.RAZAO_SOCIAL = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.OBSERVACOES = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.BAIXAR_ARQUIVO = new System.Windows.Forms.Button();
            this.Excluir_Arquivo = new System.Windows.Forms.Button();
            this.Inserir_Arquivo = new System.Windows.Forms.Button();
            this.listView1 = new System.Windows.Forms.ListView();
            this.Excluir_Cadastro = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.INICIO = new System.Windows.Forms.Button();
            this.Salvar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.Excluir_Cadastro);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.Salvar);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.MinimumSize = new System.Drawing.Size(1084, 788);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1084, 788);
            this.panel1.TabIndex = 8;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.groupBox1.Controls.Add(this.EMAIL);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.TELEFONE_2);
            this.groupBox1.Controls.Add(this.TELEFONE_1);
            this.groupBox1.Controls.Add(this.CNPJ);
            this.groupBox1.Controls.Add(this.RAZAO_SOCIAL);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(12, 82);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1060, 184);
            this.groupBox1.TabIndex = 28;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dados do Fornecedor";
            // 
            // EMAIL
            // 
            this.EMAIL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.EMAIL.Location = new System.Drawing.Point(61, 113);
            this.EMAIL.Name = "EMAIL";
            this.EMAIL.Size = new System.Drawing.Size(634, 22);
            this.EMAIL.TabIndex = 16;
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(10, 116);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(48, 16);
            this.label15.TabIndex = 15;
            this.label15.Text = "E-mail:";
            // 
            // TELEFONE_2
            // 
            this.TELEFONE_2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TELEFONE_2.Location = new System.Drawing.Point(789, 77);
            this.TELEFONE_2.Mask = "(99)00000-0000";
            this.TELEFONE_2.Name = "TELEFONE_2";
            this.TELEFONE_2.Size = new System.Drawing.Size(123, 22);
            this.TELEFONE_2.TabIndex = 14;
            // 
            // TELEFONE_1
            // 
            this.TELEFONE_1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.TELEFONE_1.Location = new System.Drawing.Point(789, 40);
            this.TELEFONE_1.Mask = "(99)00000-0000";
            this.TELEFONE_1.Name = "TELEFONE_1";
            this.TELEFONE_1.Size = new System.Drawing.Size(123, 22);
            this.TELEFONE_1.TabIndex = 13;
            // 
            // CNPJ
            // 
            this.CNPJ.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.CNPJ.Location = new System.Drawing.Point(61, 77);
            this.CNPJ.Name = "CNPJ";
            this.CNPJ.Size = new System.Drawing.Size(634, 22);
            this.CNPJ.TabIndex = 12;
            // 
            // RAZAO_SOCIAL
            // 
            this.RAZAO_SOCIAL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.RAZAO_SOCIAL.Location = new System.Drawing.Point(104, 40);
            this.RAZAO_SOCIAL.Name = "RAZAO_SOCIAL";
            this.RAZAO_SOCIAL.Size = new System.Drawing.Size(591, 22);
            this.RAZAO_SOCIAL.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(721, 83);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "Telefone 2:";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(721, 43);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 16);
            this.label5.TabIndex = 9;
            this.label5.Text = "Telefone 1:";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 83);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "CNPJ:";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Razão Social:";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(11, 282);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1061, 208);
            this.groupBox3.TabIndex = 27;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Dados complementares";
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.OBSERVACOES);
            this.groupBox4.Location = new System.Drawing.Point(6, 25);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(492, 166);
            this.groupBox4.TabIndex = 6;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Observações";
            // 
            // OBSERVACOES
            // 
            this.OBSERVACOES.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OBSERVACOES.Location = new System.Drawing.Point(13, 29);
            this.OBSERVACOES.Multiline = true;
            this.OBSERVACOES.Name = "OBSERVACOES";
            this.OBSERVACOES.Size = new System.Drawing.Size(462, 85);
            this.OBSERVACOES.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.BAIXAR_ARQUIVO);
            this.groupBox5.Controls.Add(this.Excluir_Arquivo);
            this.groupBox5.Controls.Add(this.Inserir_Arquivo);
            this.groupBox5.Controls.Add(this.listView1);
            this.groupBox5.Location = new System.Drawing.Point(545, 25);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(510, 166);
            this.groupBox5.TabIndex = 7;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Arquivos";
            // 
            // BAIXAR_ARQUIVO
            // 
            this.BAIXAR_ARQUIVO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BAIXAR_ARQUIVO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.BAIXAR_ARQUIVO.ForeColor = System.Drawing.Color.White;
            this.BAIXAR_ARQUIVO.Location = new System.Drawing.Point(189, 120);
            this.BAIXAR_ARQUIVO.Name = "BAIXAR_ARQUIVO";
            this.BAIXAR_ARQUIVO.Size = new System.Drawing.Size(110, 31);
            this.BAIXAR_ARQUIVO.TabIndex = 10;
            this.BAIXAR_ARQUIVO.Text = "Baixar arquivo";
            this.BAIXAR_ARQUIVO.UseVisualStyleBackColor = false;
            this.BAIXAR_ARQUIVO.Click += new System.EventHandler(this.BAIXAR_ARQUIVO_Click);
            // 
            // Excluir_Arquivo
            // 
            this.Excluir_Arquivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Excluir_Arquivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Excluir_Arquivo.ForeColor = System.Drawing.Color.White;
            this.Excluir_Arquivo.Location = new System.Drawing.Point(434, 120);
            this.Excluir_Arquivo.Name = "Excluir_Arquivo";
            this.Excluir_Arquivo.Size = new System.Drawing.Size(60, 31);
            this.Excluir_Arquivo.TabIndex = 8;
            this.Excluir_Arquivo.Text = "Excluir";
            this.Excluir_Arquivo.UseVisualStyleBackColor = false;
            this.Excluir_Arquivo.Click += new System.EventHandler(this.Excluir_Arquivo_Click);
            // 
            // Inserir_Arquivo
            // 
            this.Inserir_Arquivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Inserir_Arquivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Inserir_Arquivo.ForeColor = System.Drawing.Color.White;
            this.Inserir_Arquivo.Location = new System.Drawing.Point(317, 120);
            this.Inserir_Arquivo.Name = "Inserir_Arquivo";
            this.Inserir_Arquivo.Size = new System.Drawing.Size(110, 31);
            this.Inserir_Arquivo.TabIndex = 9;
            this.Inserir_Arquivo.Text = "Inserir arquivo";
            this.Inserir_Arquivo.UseVisualStyleBackColor = false;
            this.Inserir_Arquivo.Click += new System.EventHandler(this.Inserir_Arquivo_Click_1);
            // 
            // listView1
            // 
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(15, 29);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(478, 85);
            this.listView1.TabIndex = 6;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // Excluir_Cadastro
            // 
            this.Excluir_Cadastro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Excluir_Cadastro.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Excluir_Cadastro.ForeColor = System.Drawing.Color.White;
            this.Excluir_Cadastro.Location = new System.Drawing.Point(12, 507);
            this.Excluir_Cadastro.Name = "Excluir_Cadastro";
            this.Excluir_Cadastro.Size = new System.Drawing.Size(121, 30);
            this.Excluir_Cadastro.TabIndex = 26;
            this.Excluir_Cadastro.Text = "Excluir Cadastro";
            this.Excluir_Cadastro.UseVisualStyleBackColor = false;
            this.Excluir_Cadastro.Click += new System.EventHandler(this.Excluir_Cadastro_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.INICIO);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1083, 63);
            this.panel3.TabIndex = 17;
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
            // INICIO
            // 
            this.INICIO.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.INICIO.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INICIO.Location = new System.Drawing.Point(996, 26);
            this.INICIO.Name = "INICIO";
            this.INICIO.Size = new System.Drawing.Size(75, 23);
            this.INICIO.TabIndex = 1;
            this.INICIO.Text = "Início";
            this.INICIO.UseVisualStyleBackColor = true;
            this.INICIO.Click += new System.EventHandler(this.INICIO_Click);
            // 
            // Salvar
            // 
            this.Salvar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Salvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Salvar.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Salvar.ForeColor = System.Drawing.Color.White;
            this.Salvar.Location = new System.Drawing.Point(460, 507);
            this.Salvar.Name = "Salvar";
            this.Salvar.Size = new System.Drawing.Size(163, 30);
            this.Salvar.TabIndex = 16;
            this.Salvar.Text = "Salvar";
            this.Salvar.UseVisualStyleBackColor = false;
            this.Salvar.Click += new System.EventHandler(this.Salvar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(323, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 6;
            // 
            // Listar_Fornecedores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 788);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(1100, 827);
            this.Name = "Listar_Fornecedores";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button Salvar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button INICIO;
        private System.Windows.Forms.Button Excluir_Cadastro;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox OBSERVACOES;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox EMAIL;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.MaskedTextBox TELEFONE_2;
        private System.Windows.Forms.MaskedTextBox TELEFONE_1;
        private System.Windows.Forms.TextBox CNPJ;
        private System.Windows.Forms.TextBox RAZAO_SOCIAL;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button BAIXAR_ARQUIVO;
        private System.Windows.Forms.Button Excluir_Arquivo;
        private System.Windows.Forms.Button Inserir_Arquivo;
    }
}