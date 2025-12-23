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
    public partial class Listar_Cliente : Form
    {
        private string cpf;

        public Listar_Cliente(string cpfRecebido)
        {
            InitializeComponent();
            cpf = cpfRecebido;
            CarregarDados(cpf);
            CarregarArquivos();
        }






        private void CarregarDados(string cpf)
        {
            string query = "SELECT Nome, CPF, E_mail, Telefone_1, Telefone_2, CEP, Logradouro, Nº, Bairro, Cidade, Estado, Observacoes FROM Cliente_PF WHERE CPF = @cpf";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cpf", cpf);


                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    NOME.Text = reader["Nome"].ToString();
                    CPF.Text = reader["CPF"].ToString();
                    EMAIL.Text = reader["E_mail"].ToString();
                    TELEFONE_1.Text = reader["Telefone_1"].ToString();
                    TELEFONE_2.Text = reader["Telefone_2"].ToString();
                    CEP.Text = reader["CEP"].ToString();
                    LOGRADOURO.Text = reader["Logradouro"].ToString();
                    NUMERO.Text = reader["Nº"].ToString();
                    BAIRRO.Text = reader["Bairro"].ToString();
                    CIDADE.Text = reader["Cidade"].ToString();
                    ESTADO.Text = reader["Estado"].ToString();
                    OBSERVACOES.Text = reader["Observacoes"].ToString();
                }
            }
        }






        private void Salvar_Click(object sender, EventArgs e)
        {
            DialogResult confirmacao = MessageBox.Show("Deseja salvar as alterações?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                string query = "UPDATE Cliente_PF SET Nome = @Nome, E_mail = @Email, Telefone_1 = @Telefone1, Telefone_2 = @Telefone2, CEP = @CEP, Logradouro = @Logradouro, Nº = @Numero, Bairro = @Bairro, Cidade = @Cidade, Estado = @Estado, Observacoes = @Observacoes WHERE CPF = @CPF";

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nome", NOME.Text);
                    cmd.Parameters.AddWithValue("@Email", EMAIL.Text);
                    cmd.Parameters.AddWithValue("@Telefone1", TELEFONE_1.Text);
                    cmd.Parameters.AddWithValue("@Telefone2", TELEFONE_2.Text);
                    cmd.Parameters.AddWithValue("@CEP", CEP.Text);
                    cmd.Parameters.AddWithValue("@Logradouro", LOGRADOURO.Text);
                    cmd.Parameters.AddWithValue("@Numero", NUMERO.Text);
                    cmd.Parameters.AddWithValue("@Bairro", BAIRRO.Text);
                    cmd.Parameters.AddWithValue("@Cidade", CIDADE.Text);
                    cmd.Parameters.AddWithValue("Estado", ESTADO.Text);
                    cmd.Parameters.AddWithValue("@Observacoes", OBSERVACOES.Text);
                    cmd.Parameters.AddWithValue("@CPF", CPF.Text);

                    try
                    {

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Alterações salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Retornar à Tela Principal após exclusão
                        this.Close();
                    }




                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }





        private void INICIO_Click_1(object sender, EventArgs e)
        {

            this.Close();
        }








        private void Excluir_Cadastro_Click(object sender, EventArgs e)
        {
            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir este cadastro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                string query = "DELETE FROM Cliente_PF WHERE CPF = @CPF";

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CPF", CPF.Text);

                    try
                    {

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cadastro excluído com sucesso!", "Exclusão Realizada", MessageBoxButtons.OK, MessageBoxIcon.Information);



                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir cadastro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }





        private void Inserir_Arquivo_Click(object sender, EventArgs e)
        {

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Selecionar Arquivo";
                ofd.Filter = "Todos os arquivos (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    byte[] dados = File.ReadAllBytes(ofd.FileName);
                    FileInfo info = new FileInfo(ofd.FileName);

                    string query = @"INSERT INTO Arquivos_Cliente_PF 
                             (ID_Cliente_PF, Nome_Arquivo, Tipo_Arquivo, Tamanho_Arquivo_KB, Dados)
                             VALUES (
                                 (SELECT ID_Cliente_PF FROM Cliente_PF WHERE CPF = @cpf),
                                 @nome, @tipo, @tamanho, @dados
                             )";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@cpf", cpf);
                        cmd.Parameters.AddWithValue("@nome", info.Name);
                        cmd.Parameters.AddWithValue("@tipo", info.Extension);
                        cmd.Parameters.AddWithValue("@tamanho", info.Length / 1024);
                        cmd.Parameters.AddWithValue("@dados", dados);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Arquivo inserido com sucesso!");
                        CarregarArquivos();
                    }
                }
            }

        }

        private void Excluir_Arquivo_Click(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um arquivo para excluir.");
                return;
            }

            DialogResult confirmacao = MessageBox.Show("Deseja realmente excluir este arquivo?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                int idArquivo = (int)listView1.SelectedItems[0].Tag;

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM Arquivos_Cliente_PF WHERE ID_Arquivo = @id", conn);
                    cmd.Parameters.AddWithValue("@id", idArquivo);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Arquivo excluído com sucesso!");
                CarregarArquivos();
            }

        }

        private void BAIXAR_ARQUIVO_Click(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um arquivo para fazer o download.");
                return;
            }

            int idArquivo = (int)listView1.SelectedItems[0].Tag;
            string nomeArquivo = listView1.SelectedItems[0].Text;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.FileName = nomeArquivo;
                sfd.Filter = "Todos os arquivos (*.*)|*.*";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string query = "SELECT Dados FROM Arquivos_Cliente_PF WHERE ID_Arquivo = @id";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idArquivo);
                        byte[] dados = (byte[])cmd.ExecuteScalar();

                        File.WriteAllBytes(sfd.FileName, dados);
                        MessageBox.Show("Download concluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }


        }



        private void CarregarArquivos()
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();
            listView1.Columns.Add("Nome", 200);
            listView1.Columns.Add("Tipo", 80);
            listView1.Columns.Add("Tamanho (KB)", 100);
            listView1.Columns.Add("Data de Envio", 130);

            string query = @"SELECT ID_Arquivo, Nome_Arquivo, Tipo_Arquivo, Tamanho_Arquivo_KB, DataEnvio 
                     FROM Arquivos_Cliente_PF 
                     WHERE ID_Cliente_PF = (SELECT ID_Cliente_PF FROM Cliente_PF WHERE CPF = @cpf)";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cpf", cpf); // cpf é a variável passada no construtor
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["Nome_Arquivo"].ToString());
                    item.SubItems.Add(reader["Tipo_Arquivo"].ToString());
                    item.SubItems.Add(reader["Tamanho_Arquivo_KB"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(reader["DataEnvio"]).ToString("dd/MM/yyyy HH:mm"));
                    item.Tag = reader["ID_Arquivo"];
                    listView1.Items.Add(item);
                }
            }
        }
    }

}
