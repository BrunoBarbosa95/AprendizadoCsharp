using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_compras
{
    public class Item_Compra
    {
        public string Nome_Produto { get; set; }
        public int Quantidade { get; set; }


        public Item_Compra() { }

        public Item_Compra(string nome_Produto, int quantidade)
        {
            Nome_Produto = nome_Produto;
            Quantidade = quantidade;
        }

        public override string ToString()
        {
            return $"{Nome_Produto} - {Quantidade}x";
        }
    }
}
