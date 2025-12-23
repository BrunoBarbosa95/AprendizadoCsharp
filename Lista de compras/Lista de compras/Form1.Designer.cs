namespace Lista_de_compras
{
    partial class Tela_principal
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Criar_Lista = new System.Windows.Forms.Button();
            this.Editar_Lista = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Excluir_lista = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Criar_Lista
            // 
            this.Criar_Lista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Criar_Lista.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Criar_Lista.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Criar_Lista.Location = new System.Drawing.Point(74, 200);
            this.Criar_Lista.Name = "Criar_Lista";
            this.Criar_Lista.Size = new System.Drawing.Size(79, 25);
            this.Criar_Lista.TabIndex = 1;
            this.Criar_Lista.Text = "Criar Lista";
            this.Criar_Lista.UseVisualStyleBackColor = false;
            this.Criar_Lista.Click += new System.EventHandler(this.Criar_Lista_Click);
            // 
            // Editar_Lista
            // 
            this.Editar_Lista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Editar_Lista.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Editar_Lista.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Editar_Lista.Location = new System.Drawing.Point(187, 200);
            this.Editar_Lista.Name = "Editar_Lista";
            this.Editar_Lista.Size = new System.Drawing.Size(79, 25);
            this.Editar_Lista.TabIndex = 2;
            this.Editar_Lista.Text = "Editar Lista";
            this.Editar_Lista.UseVisualStyleBackColor = false;
            this.Editar_Lista.Click += new System.EventHandler(this.Editar_Lista_Click);
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(12, 22);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(444, 160);
            this.listBox1.TabIndex = 3;
            // 
            // Excluir_lista
            // 
            this.Excluir_lista.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Excluir_lista.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Excluir_lista.Font = new System.Drawing.Font("Britannic Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Excluir_lista.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Excluir_lista.Location = new System.Drawing.Point(300, 200);
            this.Excluir_lista.Name = "Excluir_lista";
            this.Excluir_lista.Size = new System.Drawing.Size(79, 25);
            this.Excluir_lista.TabIndex = 4;
            this.Excluir_lista.Text = "Exluir";
            this.Excluir_lista.UseVisualStyleBackColor = false;
            this.Excluir_lista.Click += new System.EventHandler(this.Excluir_lista_Click);
            // 
            // Tela_principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(468, 301);
            this.Controls.Add(this.Excluir_lista);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.Editar_Lista);
            this.Controls.Add(this.Criar_Lista);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Tela_principal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lista de Compras";
            this.Load += new System.EventHandler(this.Tela_principal_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Criar_Lista;
        private System.Windows.Forms.Button Editar_Lista;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button Excluir_lista;
    }
}

