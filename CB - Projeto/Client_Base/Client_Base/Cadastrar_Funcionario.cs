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
    public partial class Cadastrar_Funcionario : Form
    {
        
       
        public Cadastrar_Funcionario()
        {
            InitializeComponent();
            AtualizardataGridView();
        }


        private void Carregar_Usuarios()
        {
            // Consulta para buscar usuários do banco (sem exibir a senha)
            string query = "SELECT ID_Usuario, Login, Nivel_Acesso FROM Usuario";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Define os dados no DataGridView (ex: dgvUsuarios)
                dataGridView1.DataSource = dt;
            }
        }



        private void Salvar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(LOGIN.Text) ||
        string.IsNullOrWhiteSpace(SENHA.Text) ||
        NIVEL_ACESSO.SelectedIndex == -1)
            {
                MessageBox.Show("Preencha todos os campos obrigatórios!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmacao = MessageBox.Show(
                $"Deseja realmente salvar o usuário \"{LOGIN.Text.Trim().ToUpper()}\"?",
                "Confirmação de Cadastro",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacao != DialogResult.Yes)
            {
                return; // Cancela o salvamento
            }

            string login = LOGIN.Text.Trim().ToUpper();
            string senhaHash = Login.GerarHash(SENHA.Text.Trim());
            string nivel = NIVEL_ACESSO.Text;

            string query = "INSERT INTO Usuario (Login, SenhaHash, Nivel_Acesso) VALUES (@login, @senha, @nivel)";
            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@senha", senhaHash);
                cmd.Parameters.AddWithValue("@nivel", nivel);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Carregar_Usuarios(); // Atualiza a lista após o cadastro
                    AtualizardataGridView();

                    // Limpa os campos
                    LOGIN.Text = string.Empty;
                    SENHA.Text = string.Empty;
                    NIVEL_ACESSO.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

      



        private void Gerenciar_usuarios_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um usuário na lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Captura os dados da linha selecionada
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID_Usuario"].Value);
            string login = dataGridView1.SelectedRows[0].Cells["Login"].Value.ToString();
            string nivel = dataGridView1.SelectedRows[0].Cells["Nivel_Acesso"].Value.ToString();

            // Abre a tela com os dados preenchidos
            Listar_Funcionario listar_funcionario = new Listar_Funcionario(id, login, nivel);
            listar_funcionario.ShowDialog();
            

        }

        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Cadastrar_Funcionario_Load(object sender, EventArgs e)
        {
            Carregar_Usuarios(); // Atualiza a grade ao abrir a tela
        }

        private void INICIO_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void EXCLUIR_USUARIO_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Pega o ID do usuário selecionado
                int idUsuario = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID_Usuario"].Value);
                string login = dataGridView1.SelectedRows[0].Cells["Login"].Value.ToString();

                DialogResult confirmacao = MessageBox.Show(
                    $"Tem certeza que deseja excluir o usuário \"{login}\"?",
                    "Confirmação de Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirmacao == DialogResult.Yes)
                {
                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        string query = "DELETE FROM Usuario WHERE ID_Usuario = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", idUsuario);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Usuário excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            AtualizardataGridView(); // Atualize o DataGridView com os dados restantes
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Erro ao excluir o usuário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Selecione um usuário na lista para excluir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void AtualizardataGridView()
        {
            string query = "SELECT ID_Usuario, Login, Nivel_Acesso FROM Usuario";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Opcional: ajustar cabeçalhos e esconder colunas sensíveis
                    dataGridView1.Columns["ID_Usuario"].HeaderText = "Código";
                    dataGridView1.Columns["Login"].HeaderText = "Login";
                    dataGridView1.Columns["Nivel_Acesso"].HeaderText = "Nível de Acesso";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao atualizar lista de usuários: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
