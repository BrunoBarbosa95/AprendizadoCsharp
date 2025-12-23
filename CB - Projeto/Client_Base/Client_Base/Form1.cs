using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client_Base
{
    public partial class Login : Form
    {
       


        public Login()
        {
            InitializeComponent();
            
        }



        public static string GerarHash(string senha)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(senha);
                byte[] hash = sha.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }




        private void Entrar_Click(object sender, EventArgs e)
        {

            string login = Usuario.Text.Trim();
            string senha = Senha.Text.Trim();
            string hashSenha = GerarHash(senha);

            string query = "SELECT Nivel_Acesso, Login FROM Usuario WHERE BINARY Login = @login AND SenhaHash = @hash";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", hashSenha);

                try
                {

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        string nivelAcesso = resultado.ToString();


                        string usuarioLogado = Usuario.Text;
                        this.Hide();
                        Tela_principal tela_principal = new Tela_principal(usuarioLogado);
                        tela_principal.NivelAcessoUsuarioLogado = nivelAcesso;
                        tela_principal.Show();
                    }
                    else
                    {
                        MessageBox.Show("Login ou senha incorretos!", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);

                       
                        Senha.Text = ""; 
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao autenticar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    
                    Senha.Text = "";
                }
            }


        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

      
    }
}
