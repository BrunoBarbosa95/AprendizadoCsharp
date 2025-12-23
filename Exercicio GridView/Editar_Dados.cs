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
    public partial class Editar_Dados: Form
    {
        public Cliente Cliente { get; private set; }
        public Editar_Dados(Cliente cliente)
        {
           
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            Cliente = cliente;

            // Preenche os campos com os dados do cliente existente
            NOME.Text = cliente.Nome;
            CPF.Text = cliente.Cpf;
            EMAIL.Text = cliente.Email;
            TELEFONE.Text = cliente.Telefone;
            ENDERECO.Text = cliente.Endereco;
            CEP.Text = cliente.Cep;
            ESTADO.Text = cliente.Estado;
            OBSERVACAO.Text = cliente.Observacao;
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            Cliente.Nome = NOME.Text;
            Cliente.Cpf = CPF.Text;
            Cliente.Email = EMAIL.Text;
            Cliente.Telefone = TELEFONE.Text;
            Cliente.Endereco = ENDERECO.Text;
            Cliente.Cep = CEP.Text;
            Cliente.Estado = ESTADO.Text;
            Cliente.Observacao = OBSERVACAO.Text;

            DialogResult = DialogResult.OK;
        }
    }
}
