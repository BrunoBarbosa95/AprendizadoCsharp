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
    public partial class Tela_principal: Form
    {
        private List<Lista_De_Compras> listas = new List<Lista_De_Compras>();
        public Tela_principal()
        {
            InitializeComponent();
        }

        private void Criar_Lista_Click(object sender, EventArgs e)
        {
            Criar_Lista criar_lista = new Criar_Lista();
            if (criar_lista.ShowDialog() == DialogResult.OK)
            {
                listas.Add(criar_lista.Lista);
                AtualizarLista();
            }



        }

        private void AtualizarLista()
        {
            listBox1.Items.Clear();
            foreach (var lista in listas)
            {
                listBox1.Items.Add($"{lista.Data_Compra.ToShortDateString()} - {lista.Local_Compra}");
            }
        }

        private void Editar_Lista_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                Criar_Lista criar_lista = new Criar_Lista(listas[listBox1.SelectedIndex]);
                if (criar_lista.ShowDialog() == DialogResult.OK)
                {
                    AtualizarLista();
                }
            }
        }

        private void Excluir_lista_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                listas.RemoveAt(listBox1.SelectedIndex);
                AtualizarLista();
            }
        }

        private void Tela_principal_Load(object sender, EventArgs e)
        {

        }
    }


}
