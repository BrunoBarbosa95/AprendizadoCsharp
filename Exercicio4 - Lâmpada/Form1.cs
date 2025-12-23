using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercicio4
{
    public partial class Form1: Form
    {


        private bool lampada_acesa;
        public Form1()
        {
            InitializeComponent();

            comboBox1.Items.Add("Acender");
            comboBox1.Items.Add("Apagar");
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string escolha = comboBox1.SelectedItem.ToString();

            if (escolha == "Acender")
            {
                if (lampada_acesa)
                {
                    MessageBox.Show("A lâmpada já está acesa!");
                }
                else
                {
                    lampada_acesa = true;
                    label2.Text = "LÂMPADA ACESA";
                }
            }
            else if (escolha == "Apagar")
            {
                if (!lampada_acesa)
                {
                    MessageBox.Show("A lâmpada já está apagada!");
                }
                else
                {
                    lampada_acesa = false;
                    label2.Text = "LÂMPADA APAGADA";
                }
            }

       
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label2.Text = "LÂMPADA APAGADA";
            comboBox1.Text = " ";
        }
    }
    
}
