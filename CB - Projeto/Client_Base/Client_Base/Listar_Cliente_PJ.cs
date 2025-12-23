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
    public partial class Listar_Cliente_PJ : Form
    {

        private string cnpj;

        public Listar_Cliente_PJ(string cnpjRecebido)
        {
            InitializeComponent();
            cnpj = cnpjRecebido;
            CarregarDados(cnpj);
            CarregarArquivos();
        }


        private void CarregarDados(string cnpj)
        {
            string query = "SELECT Razao_Social, CNPJ, E_mail, Telefone_1, Telefone_2, CEP, Logradouro, Nº, Bairro, Cidade, Estado, Observacoes FROM Cliente_PJ WHERE CNPJ = @cnpj";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cnpj", cnpj);


                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    RAZAO_SOCIAL.Text = reader["Razao_Social"].ToString();
                    CNPJ.Text = reader["CNPJ"].ToString();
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

                    string query = @"INSERT INTO Arquivos_Cliente_PJ
                            (ID_Cliente_PJ, Nome_Arquivo, Tipo_Arquivo, Tamanho_Arquivo_KB, Dados)
                            VALUES (
                                (SELECT ID_Cliente_PJ FROM Cliente_PJ WHERE CNPJ = @cnpj),
                                @nome, @tipo, @tamanho, @dados
                            )";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    {
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@cnpj", cnpj);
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

            DialogResult confirmacao = MessageBox.Show(
                "Deseja realmente excluir este arquivo?",
                "Confirmação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                int idArquivo = (int)listView1.SelectedItems[0].Tag;

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM Arquivos_Cliente_PJ WHERE ID_Arquivo = @id", conn);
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
                MessageBox.Show("Selecione um arquivo para fazer o download.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idArquivo = (int)listView1.SelectedItems[0].Tag;
            string nomeArquivo = listView1.SelectedItems[0].Text;

            // Abre diálogo para escolher onde salvar
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Salvar Arquivo";
                sfd.FileName = nomeArquivo;
                sfd.Filter = "Todos os arquivos (*.*)|*.*";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string query = "SELECT Dados FROM Arquivos_Cliente_PJ WHERE ID_Arquivo = @id";

                    using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idArquivo);

                        byte[] dadosArquivo = (byte[])cmd.ExecuteScalar();

                        File.WriteAllBytes(sfd.FileName, dadosArquivo);

                        MessageBox.Show("Download concluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }









        private void Salvar_Click(object sender, EventArgs e)
        {
            DialogResult confirmacao = MessageBox.Show("Deseja salvar as alterações?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmacao == DialogResult.Yes)
            {
                string query = "UPDATE Cliente_PJ SET Razao_Social = @RazaoSocial, E_mail = @Email, Telefone_1 = @Telefone1, Telefone_2 = @Telefone2, CEP = @CEP, Logradouro = @Logradouro, Nº = @Numero, Bairro = @Bairro, Cidade = @Cidade, Estado = @Estado, Observacoes = @Observacoes WHERE CNPJ = @CNPJ";

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RazaoSocial", RAZAO_SOCIAL.Text);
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
                    cmd.Parameters.AddWithValue("@CNPJ", CNPJ.Text);

                    try
                    {

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Alterações salvas com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Close();


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }





        private void Excluir_Cadastro_Click(object sender, EventArgs e)
        {
            DialogResult confirmacao = MessageBox.Show("Tem certeza que deseja excluir este cadastro?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmacao == DialogResult.Yes)
            {
                string query = "DELETE FROM Cliente_PJ WHERE CNPJ = @CNPJ";

                using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
                {
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CNPJ", CNPJ.Text);

                    try
                    {

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cadastro excluído com sucesso!", "Exclusão Realizada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Retornar à Tela Principal após exclusão
                        this.Close();

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erro ao excluir cadastro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }





        private void INICIO_Click(object sender, EventArgs e)
        {

            this.Close();
        }





        //carregar arquivos para datagridview
        private void CarregarArquivos()
        {
            listView1.Items.Clear();
            listView1.Columns.Clear();
            listView1.Columns.Add("Nome", 200);
            listView1.Columns.Add("Tipo", 80);
            listView1.Columns.Add("Tamanho (KB)", 100);
            listView1.Columns.Add("Data de Envio", 130);

            string query = @"SELECT ID_Arquivo, Nome_Arquivo, Tipo_Arquivo, Tamanho_Arquivo_KB, DataEnvio 
                     FROM Arquivos_Cliente_PJ 
                     WHERE ID_Cliente_PJ = (SELECT ID_Cliente_PJ FROM Cliente_PJ WHERE CNPJ = @cnpj)";

            using (MySqlConnection conn = new Conexao_Banco().Abrir_Conexao())
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@cnpj", cnpj);

                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ListViewItem item = new ListViewItem(reader["Nome_Arquivo"].ToString());
                    item.SubItems.Add(reader["Tipo_Arquivo"].ToString());
                    item.SubItems.Add(reader["Tamanho_Arquivo_KB"].ToString());
                    item.SubItems.Add(Convert.ToDateTime(reader["DataEnvio"]).ToString("dd/MM/yyyy HH:mm"));
                    item.Tag = reader["ID_Arquivo"]; // Guardar o ID do arquivo
                    listView1.Items.Add(item);
                }
            }
        }

        
    }
}
