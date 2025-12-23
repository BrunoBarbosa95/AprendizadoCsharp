using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client_Base
{
    public partial class Cadastrar_Cliente : Form
    {
        
        public Cadastrar_Cliente()
        {
            InitializeComponent();
            
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Inicio_Click_1(object sender, EventArgs e)
        {
          
            this.Close();
        }

        private void Salvar_Click_1(object sender, EventArgs e)
        {
            // Verificação de campos obrigatórios
            if (string.IsNullOrWhiteSpace(Nome.Text) || string.IsNullOrWhiteSpace(CPF.Text))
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
                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        // Verifica se o CPF já existe no banco
                        string verificarCPF = "SELECT COUNT(*) FROM Cliente_PF WHERE CPF = @CPF";
                        MySqlCommand cmdVerificar = new MySqlCommand(verificarCPF, conn);
                        cmdVerificar.Parameters.AddWithValue("@CPF", CPF.Text.Trim());

                        int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());
                        if (existe > 0)
                        {
                            MessageBox.Show("Este CPF já está cadastrado!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Caso não exista, faz a inserção normalmente
                        string query = @"INSERT INTO Cliente_PF 
                        (Nome, CPF, E_mail, Telefone_1, Telefone_2, CEP, Logradouro, Nº, Bairro, Cidade, Estado, Observacoes) 
                        VALUES 
                        (@Nome, @CPF, @Email, @Telefone1, @Telefone2, @CEP, @Logradouro, @Numero, @Bairro, @Cidade, @Estado, @Observacoes)";

                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Nome", Nome.Text.Trim());
                        cmd.Parameters.AddWithValue("@CPF", CPF.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", EMAIL.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefone1", TELEFONE_1.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefone2", TELEFONE_2.Text.Trim());
                        cmd.Parameters.AddWithValue("@CEP", CEP.Text.Trim());
                        cmd.Parameters.AddWithValue("@Logradouro", LOGRADOURO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Numero", NUMERO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Bairro", BAIRRO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Cidade", CIDADE.Text.Trim());
                        cmd.Parameters.AddWithValue("@Estado", ESTADO.Text.Trim());
                        cmd.Parameters.AddWithValue("@Observacoes", OBSERVACOES.Text.Trim());

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar cliente: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        
    }
}
