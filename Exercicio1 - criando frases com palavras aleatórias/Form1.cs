using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercicio1
{
    public partial class Form1 : Form
    {

        string palavras_Armazenadas = string.Empty; // Inicializa a variável para evitar null
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica se o textBox1 tem um valor
                if (string.IsNullOrWhiteSpace(this.textBox1.Text))
                {
                    MessageBox.Show("Por favor, insira uma informação válida!");
                    
                }

                string palavras = this.textBox1.Text;
                textBox1.Clear();

                // Garante que palavras_Armazenadas seja inicializado para evitar erros
                palavras_Armazenadas = (palavras_Armazenadas ?? string.Empty) + palavras + " ";

                label2.Text = palavras_Armazenadas;
            }
            catch (Exception excecao)
            {
                // Captura erros inesperados e exibe uma mensagem para o usuário
                MessageBox.Show($"Ocorreu um erro: {excecao.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
