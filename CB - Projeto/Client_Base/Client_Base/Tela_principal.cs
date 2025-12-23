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
    public partial class Tela_principal : Form
    {

        private string usuarioLogado;
        public string NivelAcessoUsuarioLogado { get; set; }

        public Tela_principal(string usuario)
        {
            InitializeComponent();
            usuarioLogado = usuario;
            label3.Text = usuarioLogado;
        }


       

        private void Tela_principal_Load(object sender, EventArgs e)
        {
            
        }

        private void Cadastrar_Cliente_Click(object sender, EventArgs e)
        {
            Cadastrar_Cliente cadastrar_cliente = new Cadastrar_Cliente();
            cadastrar_cliente.ShowDialog();
            
        }

        private void Cadastrar_Fornecedor_Click(object sender, EventArgs e)
        {
            Cadastrar_Fornecedor cadastrar_forncedor = new Cadastrar_Fornecedor();
            cadastrar_forncedor.ShowDialog();
            
        }

        private void Buscar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(Busca.Text))
            {
                MessageBox.Show("Preencha o campo de busca antes de continuar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Busca.Focus(); // Coloca o foco no campo de texto
                Busca.SelectionStart = 0; // Volta o cursor pro início
                Busca.SelectionLength = 0;
                
                return;
            }

            string termo_Pesquisa = Busca.Text;
            string query = @"
            SELECT 'Cliente PF' AS Tipo, Nome AS NomeRazao, CPF AS Registro, Telefone_1, Telefone_2, E_mail
            FROM Cliente_PF
            WHERE Nome LIKE @termo OR CPF LIKE @termo OR Telefone_1 LIKE @termo OR Telefone_2 LIKE @termo

            UNION

            SELECT 'Cliente PJ' AS Tipo, Razao_Social AS NomeRazao, CNPJ AS Registro, Telefone_1, Telefone_2, E_mail
            FROM Cliente_PJ
            WHERE Razao_Social LIKE @termo OR CNPJ LIKE @termo OR Telefone_1 LIKE @termo OR Telefone_2 LIKE @termo

            UNION

            SELECT 'Fornecedor' AS Tipo, Razao_Social AS NomeRazao, CNPJ AS Registro, Telefone_1, Telefone_2, E_mail
            FROM Fornecedor
            WHERE Razao_Social LIKE @termo OR CNPJ LIKE @termo OR Telefone_1 LIKE @termo OR Telefone_2 LIKE @termo";



            using (MySqlConnection conn = new MySqlConnection(Conexao_Banco.Conexao))
            {
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@termo", "%" + termo_Pesquisa + "%");

                try
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                    }
                    else
                    {
                        dataGridView1.DataSource = null; // Limpa o grid
                        MessageBox.Show($"Nenhum cadastro encontrado para \"{termo_Pesquisa}\".", "Nenhum Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao buscar dados: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

       

        private void Cadastrar_Cliente_PJ_Click(object sender, EventArgs e)
        {
           Cadastrar_Cliente_PJ cadastrar_cliente_pj = new Cadastrar_Cliente_PJ();
            cadastrar_cliente_pj.ShowDialog();
            

        }

        private void area_usuarios_Click(object sender, EventArgs e)
        {




            if (NivelAcessoUsuarioLogado != "Administrador")
            {
                MessageBox.Show("Acesso restrito! Apenas usuários com nível Administrador podem acessar esta área.", "Acesso negado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cadastrar_Funcionario cadastrar_funcionario = new Cadastrar_Funcionario();
            cadastrar_funcionario.ShowDialog();




        }

        private void Abrir_Cadastro_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var linhaSelecionada = dataGridView1.SelectedRows[0];
                var tipoCadastro = linhaSelecionada.Cells["Tipo"].Value?.ToString();
                var Registro = linhaSelecionada.Cells["Registro"].Value?.ToString();

                // Verifica se a linha é válida
                if (string.IsNullOrWhiteSpace(tipoCadastro) || string.IsNullOrWhiteSpace(Registro))
                {
                    MessageBox.Show("Não foi selecionado um cadastro válido!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tipoCadastro == "Cliente PF")
                {
                    new Listar_Cliente(Registro).ShowDialog();
                }
                else if (tipoCadastro == "Cliente PJ")
                {
                    new Listar_Cliente_PJ(Registro).ShowDialog();
                }
                else if (tipoCadastro == "Fornecedor")
                {
                    new Listar_Fornecedores(Registro).ShowDialog();
                }


                Busca.Text = string.Empty;
                dataGridView1.DataSource = null;

            }
            else
            {
                MessageBox.Show("Selecione um registro antes de abrir o cadastro!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            

        }

        private void Tela_principal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult resultado = MessageBox.Show(
                    "Tem certeza que deseja sair do sistema?",
                    "Confirmação de saída",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else 
                {
                    Application.Exit();

                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var resultado = MessageBox.Show(
             "Deseja realmente terminar a sessão?",
             "Confirmação de Logout",
             MessageBoxButtons.YesNo,
             MessageBoxIcon.Question
     );

            if (resultado == DialogResult.Yes)
            {
                
                Application.Restart();

            }
        }
    }
}
