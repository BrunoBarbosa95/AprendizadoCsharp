namespace Client_Base
{
    partial class Tela_principal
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
            System.Windows.Forms.Button Abrir_Cadastro;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Tela_principal));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.area_usuarios = new System.Windows.Forms.Button();
            this.Cadastrar_Cliente_PJ = new System.Windows.Forms.Button();
            this.Cadastrar_Cliente = new System.Windows.Forms.Button();
            this.Cadastrar_Fornecedor = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Busca = new System.Windows.Forms.TextBox();
            this.Buscar = new System.Windows.Forms.Button();
            Abrir_Cadastro = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // Abrir_Cadastro
            // 
            Abrir_Cadastro.Anchor = System.Windows.Forms.AnchorStyles.None;
            Abrir_Cadastro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            Abrir_Cadastro.ForeColor = System.Drawing.Color.White;
            Abrir_Cadastro.Location = new System.Drawing.Point(464, 323);
            Abrir_Cadastro.Name = "Abrir_Cadastro";
            Abrir_Cadastro.Size = new System.Drawing.Size(121, 30);
            Abrir_Cadastro.TabIndex = 26;
            Abrir_Cadastro.Text = "Abrir Cadastro";
            Abrir_Cadastro.UseVisualStyleBackColor = false;
            Abrir_Cadastro.Click += new System.EventHandler(this.Abrir_Cadastro_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.area_usuarios);
            this.groupBox1.Controls.Add(this.Cadastrar_Cliente_PJ);
            this.groupBox1.Controls.Add(this.Cadastrar_Cliente);
            this.groupBox1.Controls.Add(this.Cadastrar_Fornecedor);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 92);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1056, 191);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Minhas Funcionalidades";
            // 
            // area_usuarios
            // 
            this.area_usuarios.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.area_usuarios.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.area_usuarios.Image = global::Client_Base.Properties.Resources.Group;
            this.area_usuarios.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.area_usuarios.Location = new System.Drawing.Point(742, 46);
            this.area_usuarios.Name = "area_usuarios";
            this.area_usuarios.Size = new System.Drawing.Size(92, 100);
            this.area_usuarios.TabIndex = 11;
            this.area_usuarios.Text = "Gerenciar usuários";
            this.area_usuarios.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.area_usuarios.UseVisualStyleBackColor = true;
            this.area_usuarios.Click += new System.EventHandler(this.area_usuarios_Click);
            // 
            // Cadastrar_Cliente_PJ
            // 
            this.Cadastrar_Cliente_PJ.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Cadastrar_Cliente_PJ.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cadastrar_Cliente_PJ.Image = global::Client_Base.Properties.Resources.adicionar;
            this.Cadastrar_Cliente_PJ.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Cadastrar_Cliente_PJ.Location = new System.Drawing.Point(377, 46);
            this.Cadastrar_Cliente_PJ.Name = "Cadastrar_Cliente_PJ";
            this.Cadastrar_Cliente_PJ.Size = new System.Drawing.Size(93, 100);
            this.Cadastrar_Cliente_PJ.TabIndex = 10;
            this.Cadastrar_Cliente_PJ.Text = "Cadastrar Cliente - PJ";
            this.Cadastrar_Cliente_PJ.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Cadastrar_Cliente_PJ.UseVisualStyleBackColor = true;
            this.Cadastrar_Cliente_PJ.Click += new System.EventHandler(this.Cadastrar_Cliente_PJ_Click);
            // 
            // Cadastrar_Cliente
            // 
            this.Cadastrar_Cliente.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Cadastrar_Cliente.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cadastrar_Cliente.Image = global::Client_Base.Properties.Resources.adicionar;
            this.Cadastrar_Cliente.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Cadastrar_Cliente.Location = new System.Drawing.Point(206, 46);
            this.Cadastrar_Cliente.Name = "Cadastrar_Cliente";
            this.Cadastrar_Cliente.Size = new System.Drawing.Size(93, 100);
            this.Cadastrar_Cliente.TabIndex = 7;
            this.Cadastrar_Cliente.Text = "Cadastrar Cliente - PF";
            this.Cadastrar_Cliente.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Cadastrar_Cliente.UseVisualStyleBackColor = true;
            this.Cadastrar_Cliente.Click += new System.EventHandler(this.Cadastrar_Cliente_Click);
            // 
            // Cadastrar_Fornecedor
            // 
            this.Cadastrar_Fornecedor.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Cadastrar_Fornecedor.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Cadastrar_Fornecedor.Image = global::Client_Base.Properties.Resources.fornecedor;
            this.Cadastrar_Fornecedor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Cadastrar_Fornecedor.Location = new System.Drawing.Point(564, 46);
            this.Cadastrar_Fornecedor.Name = "Cadastrar_Fornecedor";
            this.Cadastrar_Fornecedor.Size = new System.Drawing.Size(92, 100);
            this.Cadastrar_Fornecedor.TabIndex = 9;
            this.Cadastrar_Fornecedor.Text = "Cadastrar Fornecedor";
            this.Cadastrar_Fornecedor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Cadastrar_Fornecedor.UseVisualStyleBackColor = true;
            this.Cadastrar_Fornecedor.Click += new System.EventHandler(this.Cadastrar_Fornecedor_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.linkLabel1);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(-4, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1088, 63);
            this.panel3.TabIndex = 6;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.Image = global::Client_Base.Properties.Resources.logado;
            this.pictureBox3.Location = new System.Drawing.Point(792, 12);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(40, 41);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 7;
            this.pictureBox3.TabStop = false;
            // 
            // linkLabel1
            // 
            this.linkLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.DisabledLinkColor = System.Drawing.Color.Red;
            this.linkLabel1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.ForeColor = System.Drawing.Color.White;
            this.linkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.linkLabel1.LinkColor = System.Drawing.Color.White;
            this.linkLabel1.Location = new System.Drawing.Point(1029, 32);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(51, 16);
            this.linkLabel1.TabIndex = 6;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Logout";
            this.linkLabel1.VisitedLinkColor = System.Drawing.Color.Red;
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(838, 19);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 32);
            this.label3.TabIndex = 5;
            this.label3.Text = "label3";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Client_Base.Properties.Resources.CB__2__Photoroom;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(67, 63);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 4;
            this.pictureBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(476, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 22);
            this.label2.TabIndex = 3;
            this.label2.Text = "Menu Principal";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1084, 788);
            this.panel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(476, 764);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 15);
            this.label1.TabIndex = 8;
            this.label1.Text = "2025 - Nova Geração Tecnologia";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.pictureBox1.Image = global::Client_Base.Properties.Resources.sem_fundo_imagem;
            this.pictureBox1.Location = new System.Drawing.Point(453, 764);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(17, 15);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Controls.Add(Abrir_Cadastro);
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Controls.Add(this.Busca);
            this.groupBox2.Controls.Add(this.Buscar);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(12, 322);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1056, 368);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pesquisar";
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(171, 122);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(707, 185);
            this.dataGridView1.TabIndex = 9;
            // 
            // Busca
            // 
            this.Busca.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Busca.Location = new System.Drawing.Point(171, 40);
            this.Busca.Name = "Busca";
            this.Busca.Size = new System.Drawing.Size(577, 22);
            this.Busca.TabIndex = 0;
            // 
            // Buscar
            // 
            this.Buscar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.Buscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Buscar.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Buscar.Image = global::Client_Base.Properties.Resources.pesquisar;
            this.Buscar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Buscar.Location = new System.Drawing.Point(791, 21);
            this.Buscar.Name = "Buscar";
            this.Buscar.Size = new System.Drawing.Size(87, 80);
            this.Buscar.TabIndex = 8;
            this.Buscar.Text = "Buscar";
            this.Buscar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.Buscar.UseVisualStyleBackColor = true;
            this.Buscar.Click += new System.EventHandler(this.Buscar_Click);
            // 
            // Tela_principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1084, 788);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial Narrow", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1100, 827);
            this.Name = "Tela_principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Client Base";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Tela_principal_FormClosing);
            this.Load += new System.EventHandler(this.Tela_principal_Load);
            this.groupBox1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button area_usuarios;
        private System.Windows.Forms.Button Cadastrar_Cliente_PJ;
        private System.Windows.Forms.Button Cadastrar_Cliente;
        private System.Windows.Forms.Button Cadastrar_Fornecedor;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox Busca;
        private System.Windows.Forms.Button Buscar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}