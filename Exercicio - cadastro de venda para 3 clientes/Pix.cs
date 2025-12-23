using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
    internal class Pix : IPagamento
    {
        public void Processar_Pagamento()
        
        {
            Console.WriteLine("Pagamento processado via Pix.");
        
        }

    }
}
