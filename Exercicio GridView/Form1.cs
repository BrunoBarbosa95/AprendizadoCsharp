using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Exercicio_GridView
{
    public partial class Tela_inicial: Form
    {
        private List<Cliente> lista_clientes = new List<Cliente>();
        public Tela_inicial()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;


        }

        private void INSERIR_Click(object sender, EventArgs e)
        {
            var Inserir_Dados = new Inserir_Dados();
            if (Inserir_Dados.ShowDialog() == DialogResult.OK)
            {
                lista_clientes.Add(Inserir_Dados.Cliente); // Adiciona o cliente preenchido
                MessageBox.Show("Cliente salvo com sucesso!");

                AtualizarDataGridView();
            }

        }

        private void EDITAR_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica se há uma linha selecionada
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
                {
                    int indice_linha = dataGridView1.CurrentRow.Index;

                    // Certifica que o índice está dentro dos limites da lista
                    if (indice_linha >= 0 && indice_linha < lista_clientes.Count)
                    {
                        Cliente clienteSelecionado = lista_clientes[indice_linha];
                        Editar_Dados Editar_Dados = new Editar_Dados(clienteSelecionado);
                        Editar_Dados.ShowDialog();

                        
                        AtualizarDataGridView();
                    }
                    else
                    {
                        MessageBox.Show("O índice selecionado é inválido.");
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, selecione uma linha antes de editar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao tentar editar: {ex.Message}");
            }
        }

        private void EXCLUIR_Click(object sender, EventArgs e)
        {
            // Verifica se há uma linha selecionada no DataGridView
            if (dataGridView1.SelectedCells.Count > 0)
            {
                int indice_linha = dataGridView1.SelectedCells[0].RowIndex; // Obtém o índice da linha selecionada
                lista_clientes.RemoveAt(indice_linha); // Remove o cliente da lista com base no índice
                MessageBox.Show("Cliente excluído com sucesso!");


                AtualizarDataGridView(); 
            }
            else
            {
                MessageBox.Show("Selecione um cliente para excluir.");
            }
        }

        private void AtualizarDataGridView()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista_clientes;
        }

       
    }
}
