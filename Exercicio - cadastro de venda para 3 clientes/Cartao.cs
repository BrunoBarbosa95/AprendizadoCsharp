using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
    internal class Cartao : IPagamento
    {

        public void Processar_Pagamento()
        {

            Console.WriteLine("Pagamento processado via cartão");
        }


    }
}
