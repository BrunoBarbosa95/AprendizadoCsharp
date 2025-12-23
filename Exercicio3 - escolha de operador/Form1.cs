using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Exercicio3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
          
            InitializeComponent();

            // Adicionar opções ao ComboBox
            comboBox2.Items.Add("soma");
            comboBox2.Items.Add("subtração");
            comboBox2.Items.Add("multiplicação");
            comboBox2.Items.Add("divisão");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Obter valores inseridos pelo usuário
                double num1 = Convert.ToDouble(textBox4.Text);
                double num2 = Convert.ToDouble(textBox5.Text);
                string operador = comboBox2.SelectedItem.ToString();

                double resultado;

                // Realizar cálculo com base no operador selecionado
                switch (operador)
                {
                    case "soma":
                        resultado = num1 + num2;
                        break;
                    case "subtração":
                        resultado = num1 - num2;
                        break;
                    case "multiplicação":
                        resultado = num1 * num2;
                        break;
                    case "divisão":
                        if (num2 == 0)
                        {
                            MessageBox.Show("Erro: Divisão por zero não é permitida.");
                            return;
                        }
                        resultado = num1 / num2;
                        break;
                    default:
                        MessageBox.Show("Operador inválido. Escolha entre 'soma', 'subtração', 'multiplicação' ou 'divisão'.");
                        return;
                }

                // Exibir o resultado
                textBox6.Text = $"{resultado}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Erro: Insira valores numéricos válidos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado: " + ex.Message);
            }
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            textBox4.Text = " ";
            textBox5.Text = " ";
            textBox6.Text = " ";
            comboBox2.Text = " ";
        }
    }
}
