namespace Client_Base
{
    partial class Alterar_Senha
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nova_senha = new System.Windows.Forms.TextBox();
            this.confirmar_senha = new System.Windows.Forms.TextBox();
            this.LOGIN = new System.Windows.Forms.Label();
            this.Mudar_senha = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(108, 19);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nova Senha:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(28, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 19);
            this.label3.TabIndex = 11;
            this.label3.Text = "Confirmar Senha:";
            // 
            // nova_senha
            // 
            this.nova_senha.Location = new System.Drawing.Point(175, 121);
            this.nova_senha.Name = "nova_senha";
            this.nova_senha.PasswordChar = '*';
            this.nova_senha.Size = new System.Drawing.Size(151, 20);
            this.nova_senha.TabIndex = 12;
            // 
            // confirmar_senha
            // 
            this.confirmar_senha.Location = new System.Drawing.Point(175, 153);
            this.confirmar_senha.Name = "confirmar_senha";
            this.confirmar_senha.PasswordChar = '*';
            this.confirmar_senha.Size = new System.Drawing.Size(151, 20);
            this.confirmar_senha.TabIndex = 13;
            // 
            // LOGIN
            // 
            this.LOGIN.AutoSize = true;
            this.LOGIN.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LOGIN.Location = new System.Drawing.Point(125, 28);
            this.LOGIN.Name = "LOGIN";
            this.LOGIN.Size = new System.Drawing.Size(0, 29);
            this.LOGIN.TabIndex = 34;
            this.LOGIN.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Mudar_senha
            // 
            this.Mudar_senha.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.Mudar_senha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(107)))), ((int)(((byte)(200)))));
            this.Mudar_senha.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Mudar_senha.ForeColor = System.Drawing.Color.White;
            this.Mudar_senha.Location = new System.Drawing.Point(130, 206);
            this.Mudar_senha.Name = "Mudar_senha";
            this.Mudar_senha.Size = new System.Drawing.Size(101, 27);
            this.Mudar_senha.TabIndex = 35;
            this.Mudar_senha.Text = "Alterar senha";
            this.Mudar_senha.UseVisualStyleBackColor = false;
            this.Mudar_senha.Click += new System.EventHandler(this.Mudar_senha_Click);
            // 
            // Alterar_Senha
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(354, 272);
            this.Controls.Add(this.Mudar_senha);
            this.Controls.Add(this.LOGIN);
            this.Controls.Add(this.confirmar_senha);
            this.Controls.Add(this.nova_senha);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximumSize = new System.Drawing.Size(370, 311);
            this.MinimumSize = new System.Drawing.Size(370, 311);
            this.Name = "Alterar_Senha";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Alterar_Senha_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox nova_senha;
        private System.Windows.Forms.TextBox confirmar_senha;
        private System.Windows.Forms.Label LOGIN;
        private System.Windows.Forms.Button Mudar_senha;
    }
}