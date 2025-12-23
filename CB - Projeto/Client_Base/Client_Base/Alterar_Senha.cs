using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client_Base
{
    public partial class Alterar_Senha : Form
    {

        private string loginUsuario;
        public Alterar_Senha(string login)
        {
            InitializeComponent();
            loginUsuario = login;
            LOGIN.Text = login; // mostra para qual usuário a senha será alterada
        }

        private void Alterar_Senha_Load(object sender, EventArgs e)
        {

        }


        private void panel3_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void Mudar_senha_Click(object sender, EventArgs e)
        {
            string nova = nova_senha.Text.Trim();
            string confirmar = confirmar_senha.Text.Trim();

            if (string.IsNullOrEmpty(nova) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("Preencha os dois campos de senha.", "Campos obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nova != confirmar)
            {
                MessageBox.Show("As senhas não coincidem.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hash = Login.GerarHash(nova); // senha protegida com SHA256

            string query = "UPDATE Usuario SET SenhaHash = @senha WHERE Login = @login";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@senha", hash);
                cmd.Parameters.AddWithValue("@login", loginUsuario);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Senha atualizada com sucesso!", "Feito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar senha: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
