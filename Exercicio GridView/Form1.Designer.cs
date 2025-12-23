namespace Exercicio_GridView
{
    partial class Tela_inicial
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.INSERIR = new System.Windows.Forms.Button();
            this.EDITAR = new System.Windows.Forms.Button();
            this.EXCLUIR = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 30);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(385, 331);
            this.dataGridView1.TabIndex = 0;
            // 
            // INSERIR
            // 
            this.INSERIR.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.INSERIR.Location = new System.Drawing.Point(12, 394);
            this.INSERIR.Name = "INSERIR";
            this.INSERIR.Size = new System.Drawing.Size(112, 32);
            this.INSERIR.TabIndex = 1;
            this.INSERIR.Text = "INSERIR";
            this.INSERIR.UseVisualStyleBackColor = true;
            this.INSERIR.Click += new System.EventHandler(this.INSERIR_Click);
            // 
            // EDITAR
            // 
            this.EDITAR.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EDITAR.Location = new System.Drawing.Point(146, 394);
            this.EDITAR.Name = "EDITAR";
            this.EDITAR.Size = new System.Drawing.Size(116, 31);
            this.EDITAR.TabIndex = 2;
            this.EDITAR.Text = "EDITAR";
            this.EDITAR.UseVisualStyleBackColor = true;
            this.EDITAR.Click += new System.EventHandler(this.EDITAR_Click);
            // 
            // EXCLUIR
            // 
            this.EXCLUIR.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EXCLUIR.Location = new System.Drawing.Point(280, 394);
            this.EXCLUIR.Name = "EXCLUIR";
            this.EXCLUIR.Size = new System.Drawing.Size(117, 31);
            this.EXCLUIR.TabIndex = 3;
            this.EXCLUIR.Text = "EXCLUIR";
            this.EXCLUIR.UseVisualStyleBackColor = true;
            this.EXCLUIR.Click += new System.EventHandler(this.EXCLUIR_Click);
            // 
            // Tela_inicial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 453);
            this.Controls.Add(this.EXCLUIR);
            this.Controls.Add(this.EDITAR);
            this.Controls.Add(this.INSERIR);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Tela_inicial";
            this.Text = "Cadastro de clientes";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button INSERIR;
        private System.Windows.Forms.Button EDITAR;
        private System.Windows.Forms.Button EXCLUIR;
    }
}

