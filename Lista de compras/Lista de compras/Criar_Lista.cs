using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_de_compras
{
    public partial class Criar_Lista: Form
    {
        public Lista_De_Compras Lista { get; set; }
        public Criar_Lista(Lista_De_Compras lista = null)
        {
            InitializeComponent();
            Lista = lista ?? new Lista_De_Compras { Data_Compra = DateTime.Now };
            if (lista != null) PreencherDados();
        }

        private void PreencherDados()
        {
            textBox2.Text = Lista.Local_Compra;
            dateTimePicker1.Value = Lista.Data_Compra;
            AtualizarListaItens();
        }

        private void AtualizarListaItens()
        {
            listBox1.Items.Clear();
            foreach (var item in Lista.Itens)
            {
                listBox1.Items.Add(item.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Lista.Itens.RemoveAt(listBox1.SelectedIndex);
                AtualizarListaItens();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox4.Text) && int.TryParse(textBox1.Text, out int qtd))
            {
                Lista.Itens.Add(new Item_Compra { Nome_Produto = textBox4.Text, Quantidade = qtd });
                AtualizarListaItens();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lista.Local_Compra = textBox2.Text;
            Lista.Data_Compra = dateTimePicker1.Value;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
