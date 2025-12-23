using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_de_compras
{
    public class Lista_De_Compras
    {
        public string Nome { get; set; }
        public DateTime Data_Compra { get; set; }
        public string Local_Compra { get; set; }
        public List<Item_Compra> Itens { get; set; } = new List<Item_Compra>();
    
    public Lista_De_Compras() { }

    public Lista_De_Compras(string nome, DateTime data_Compra, string local_Compra, List<Item_Compra> itens)
        {
            Nome = nome;
            Data_Compra = data_Compra;
            Local_Compra = local_Compra;
            Itens = itens;
        }
    }


}
