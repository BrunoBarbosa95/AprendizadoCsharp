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
    public partial class Cadastrar_Fornecedor : Form
    {
        
        public Cadastrar_Fornecedor()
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
                    string query = "INSERT INTO Fornecedor (Razao_Social, CNPJ, E_mail, Telefone_1, Telefone_2, Observacoes) VALUES (@RazaoSocial, @CNPJ, @Email, @Telefone1, @Telefone2, @Observacoes)";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@RazaoSocial", RAZAO_SOCIAL.Text);
                        cmd.Parameters.AddWithValue("@CNPJ", CNPJ.Text);
                        cmd.Parameters.AddWithValue("@Email", EMAIL.Text);
                        cmd.Parameters.AddWithValue("@Telefone1", TELEFONE_1.Text);
                        cmd.Parameters.AddWithValue("@Telefone2", TELEFONE_2.Text);
                        cmd.Parameters.AddWithValue("@Observacoes", OBSERVACOES.Text);

                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Fornecedor cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close(); // Fecha a tela após o cadastro
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar fornecedor: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void INICIO_Click_1(object sender, EventArgs e)
        {
            
            this.Close();
        }
    }

      
    
}
