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
    public partial class Listar_Funcionario : Form
    {
        private int usuarioId;
        private string loginOriginal;
        public Listar_Funcionario(int id,  string login, string nivelAcesso)
        {
            InitializeComponent();

            usuarioId = id;
            LOGIN.Text = login;
            LOGIN.ReadOnly = true; // impede edição
            NIVEL_ACESSO.Text = nivelAcesso;

            loginOriginal = login; // para usar depois se precisar atualizar no banco
            ID.Enabled = false; // impede edição

            ID.Text = id.ToString();
        }


        private void Salvar_Click(object sender, EventArgs e)
        {

            string novoNivel = NIVEL_ACESSO.Text;

            DialogResult resposta = MessageBox.Show(
                "Tem certeza que deseja salvar as alterações no nível de acesso?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta == DialogResult.Yes)
            {
                string query = "UPDATE Usuario SET Nivel_Acesso = @nivel WHERE ID_Usuario = @id";

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nivel", novoNivel);
                    cmd.Parameters.AddWithValue("@id", usuarioId);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Usuário atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao atualizar usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Alteração cancelada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void INICIO_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void Alterar_senha_Click(object sender, EventArgs e)
        {
            string login = LOGIN.Text.Trim();

            if (string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Login do usuário não está preenchido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Alterar_Senha tela = new Alterar_Senha(login); // envia o login do usuário atual
            tela.ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
