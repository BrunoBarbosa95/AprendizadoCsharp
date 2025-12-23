using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio_GridView
{
    public class Cliente
    {
        public string Nome { get; set; }
        public string Cpf {  get; set; }
        public string Email { get; set; }      
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string Cep { get; set; }
        public string Estado { get; set; }

        public string Observacao { get; set; }


        public Cliente() { }
        public Cliente (string nome, string cpf, string email, string telefone, string endereco, string cep, string estado, string observacao)
        {
            this.Nome = nome;
            this.Cpf = cpf;
            this.Email = email;
            this.Telefone = telefone;
            this.Endereco = endereco;
            this.Cep = cep;
            this.Estado = estado;
            this.Observacao = observacao;

        }


    }
}
