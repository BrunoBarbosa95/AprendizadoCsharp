using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio03
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Agenda> agenda = new List<Agenda>();

            for (int i = 1; i <= 3; i++) // Repetição para 3 clientes
            {
                Console.Clear();
                Console.WriteLine($"\nCadastro do {i}º paciente:");

                /* Solicita dados do cliente */
                Console.Write("Digite o nome do paciente: ");
                string nome = Console.ReadLine();

                Console.Write("Digite o CPF do paciente: ");
                string cpf = Console.ReadLine();

                /* Cria um objeto Cliente */
                Paciente paciente = new Paciente(nome, cpf);

                /* Exibe opções de pagamento */
                Console.WriteLine("\nEscolha a forma de agendamento:");
                Console.WriteLine("1 - Presencial");
                Console.WriteLine("2 - Atendimento domiciliar");
                Console.WriteLine("3 - Teleconsulta ");

                Console.Write("Opção: ");
                int opcao = int.Parse(Console.ReadLine());


                IAgendamento agendamento;

                switch (opcao)
                {
                    case 1:
                        agendamento = new Presencial();
                        break;
                    case 2:
                        agendamento = new Atendimento_Domiciliar();
                        break;
                    case 3:
                        agendamento = new Teleconsulta();
                        break;
                    default:
                        agendamento = new Presencial();
                        break;
                }

                /* Cria a venda para o cliente e adiciona à lista */
                Agenda Agenda = new Agenda(paciente, agendamento);
                agenda.Add(Agenda);
            }


            /* Processa todas as vendas */
            Console.WriteLine("\nProcessando agendamento...");
            foreach (var agendas in agenda)
            {
                agendas.Finalizar_Agendamento();
            }

            Console.WriteLine("\nTodos os agendamentos foram processados! Pressione qualquer tecla para sair...");
            Console.ReadKey();


        }
    }
}
