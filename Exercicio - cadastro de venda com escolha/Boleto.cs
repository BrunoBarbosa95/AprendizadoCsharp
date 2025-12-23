using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio02
{
    class Boleto : IPagamento
    {
        public void Processar_Pagamento()
        {

            Console.WriteLine("Pagamento processado via Boleto.");
        }

    }
}
