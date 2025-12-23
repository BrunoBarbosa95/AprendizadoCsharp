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
    public partial class Cadastrar_Cliente_PJ : Form
    {
        
        public Cadastrar_Cliente_PJ()
        {
            InitializeComponent();
           
        }


        private void Salvar_Click(object sender, EventArgs e)
        {

            // Verificação de campos obrigatórios
            if (string.IsNullOrWhiteSpace(RAZAO_SOCIAL.Text) || string.IsNullOrWhiteSpace(CNPJ.Text))
            {
                MessageBox.Show("Preencha os campos obrigatórios antes de salvar!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Cancela a ação se os campos estiverem vazios
            }


            // Exibe um alerta de confirmação
            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja salvar este cadastro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                try
                {
                    string query = "INSERT INTO Cliente_PJ (Razao_Social, CNPJ, E_mail, Telefone_1, Telefone_2, CEP, Logradouro, Nº, Bairro, Cidade, Estado, Observacoes) VALUES (@RazaoSocial, @CNPJ, @Email, @Telefone1, @Telefone2, @CEP, @Logradouro, @Numero, @Bairro, @Cidade, @Estado, @Observacoes)";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@RazaoSocial", RAZAO_SOCIAL.Text);
                        cmd.Parameters.AddWithValue("@CNPJ", CNPJ.Text);
                        cmd.Parameters.AddWithValue("@Email", EMAIL.Text);
                        cmd.Parameters.AddWithValue("@Telefone1", TELEFONE_1.Text);
                        cmd.Parameters.AddWithValue("@Telefone2", TELEFONE_2.Text);
                        cmd.Parameters.AddWithValue("@CEP", CEP.Text);
                        cmd.Parameters.AddWithValue("@Logradouro", LOGRADOURO.Text);
                        cmd.Parameters.AddWithValue("@Numero", NUMERO.Text);
                        cmd.Parameters.AddWithValue("@Bairro", BAIRRO.Text);
                        cmd.Parameters.AddWithValue("@Cidade", CIDADE.Text);
                        cmd.Parameters.AddWithValue("@Estado", ESTADO.Text);
                        cmd.Parameters.AddWithValue("@Observacoes", OBSERVACOES.Text);

                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cliente PJ cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close(); // Fecha a tela após o cadastro
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar cliente PJ: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void INICIO_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
    }
}
