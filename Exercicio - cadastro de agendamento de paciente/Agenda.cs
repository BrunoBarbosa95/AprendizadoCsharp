using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio03
{
    class Agenda
    {
        //Classe venda gerencia a venda e o pagamento
        public Paciente Paciente { get; set; }
        public IAgendamento Forma_De_Agendamento{ get; set; }

        public Agenda(Paciente paciente, IAgendamento forma_de_agendamento)
        {
            Paciente = paciente;
            Forma_De_Agendamento = forma_de_agendamento;
        }

        public void Finalizar_Agendamento()
        {
            Console.WriteLine($"\nAgendamento finalizado para {Paciente.Nome} (CPF: {Paciente.CPF})");
            Forma_De_Agendamento.Agendar_Consulta();


        }
    }
}
