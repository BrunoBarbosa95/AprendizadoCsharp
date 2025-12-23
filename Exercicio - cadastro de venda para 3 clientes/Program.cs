using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Venda> vendas = new List<Venda>();

            for (int i = 1; i <= 3; i++) // Repetição para 3 clientes
            {
                Console.Clear();
                Console.WriteLine($"\nCadastro do {i}º Cliente:");

                /* Solicita dados do cliente */
                Console.Write("Digite o nome do cliente: ");
                string nome = Console.ReadLine();

                Console.Write("Digite o CPF do cliente: ");
                string cpf = Console.ReadLine();

                /* Cria um objeto Cliente */
                Cliente cliente = new Cliente(nome, cpf);

                /* Exibe opções de pagamento */
                Console.WriteLine("\nEscolha a forma de pagamento:");
                Console.WriteLine("1 - Cartão");
                Console.WriteLine("2 - Pix");
                Console.WriteLine("3 - Boleto");

                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());
               

                IPagamento pagamento;

                switch (opcao)
                {
                    case 1:
                        pagamento = new Cartao();
                        break;
                    case 2:
                        pagamento = new Pix();
                        break;
                    case 3:
                        pagamento = new Boleto();
                        break;
                    default:
                        pagamento = new Pix();
                        break;
                }

                /* Cria a venda para o cliente e adiciona à lista */
                Venda venda = new Venda(cliente, pagamento);
                vendas.Add(venda);
            }
            

            /* Processa todas as vendas */
            Console.WriteLine("\nProcessando vendas...");
            foreach (var venda in vendas)
            {
                venda.Finalizar_Venda();
            }

            Console.WriteLine("\nTodas as vendas foram processadas! Pressione qualquer tecla para sair...");
            Console.ReadKey();




        }
    }
}
