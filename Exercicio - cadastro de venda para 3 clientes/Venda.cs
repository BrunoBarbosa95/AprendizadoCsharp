using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
    internal class Venda
    {
        //Classe venda gerencia a venda e o pagamento
        public Cliente Cliente { get; set; }
        public IPagamento Forma_De_Pagamento { get; set; }

        public Venda(Cliente cliente, IPagamento forma_De_Pagamento)
        {
            Cliente = cliente;
            Forma_De_Pagamento = forma_De_Pagamento;
        }

        public void Finalizar_Venda()
        {
            Console.WriteLine($"\nVenda finalizada para {Cliente.Nome} (CPF: {Cliente.CPF})");
            Forma_De_Pagamento.Processar_Pagamento();


        }
    }
}
