using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercicio_GridView
{
    public partial class Inserir_Dados: Form
    {
        public Cliente Cliente { get; private set; }
        public Inserir_Dados()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;


            Cliente = new Cliente();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validações antes de atribuir os valores aos campos do cliente
            if (string.IsNullOrWhiteSpace(NOME.Text))
            {
                MessageBox.Show("O campo 'Nome' não pode estar vazio. Por favor, preencha corretamente.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CPF.Text) || CPF.Text.Length != 11)
            {
                MessageBox.Show("O campo 'CPF' está inválido. Certifique-se de que tenha 11 dígitos.");
                return;
            }

            if (string.IsNullOrWhiteSpace(EMAIL.Text) || !EMAIL.Text.Contains("@"))
            {
                MessageBox.Show("O campo 'Email' está inválido. Por favor, insira um email válido.");
                return;
            }

            if (string.IsNullOrWhiteSpace(TELEFONE.Text) || TELEFONE.Text.Length < 10)
            {
                MessageBox.Show("O campo 'Telefone' está inválido. Certifique-se de que tenha ao menos 10 caracteres.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ENDERECO.Text))
            {
                MessageBox.Show("O campo 'Endereço' não pode estar vazio.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CEP.Text) || CEP.Text.Length != 8)
            {
                MessageBox.Show("O campo 'CEP' deve ter exatamente 8 dígitos.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ESTADO.Text))
            {
                MessageBox.Show("O campo 'Estado' não pode estar vazio.");
                return;
            }

            // Se todas as validações passarem, atribui os valores aos campos do cliente
            Cliente.Nome = NOME.Text.Trim();
            Cliente.Cpf = CPF.Text.Trim();
            Cliente.Email = EMAIL.Text.Trim();
            Cliente.Telefone = TELEFONE.Text.Trim();
            Cliente.Endereco = ENDERECO.Text.Trim();
            Cliente.Cep = CEP.Text.Trim();
            Cliente.Estado = ESTADO.Text.Trim();
            Cliente.Observacao = OBSERVACAO.Text.Trim();

            DialogResult = DialogResult.OK; // Fecha o formulário e confirma a inserção
        }
    }
}
