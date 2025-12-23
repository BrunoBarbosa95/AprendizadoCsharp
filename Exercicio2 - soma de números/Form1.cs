using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Exercicio2
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int num1, num2;

            bool conversao1 = int.TryParse(textBox1.Text, out num1);
            bool conversao2 = int.TryParse(textBox2.Text, out num2);

           
            if (conversao1 && conversao2)
            {
                
                int soma = num1 + num2;
                label3.Text = soma.ToString();
            }
            else
            {
                
                MessageBox.Show("Insira valores numéricos válidos!");
                textBox1.Clear();
                textBox2.Clear();
                
            }



        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            label3.Text = "";


        }
    }
}
