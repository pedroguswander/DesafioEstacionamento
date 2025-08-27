using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;


namespace DesafioEstacionamento
{
    public class ProgramaEstacionamento
    {

        static void Main(string[] args)
        {
            Console.WriteLine("Digite o preço inicial");
            int precoInicial = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o preço por hora");
            int precoPorHora = Convert.ToInt32(Console.ReadLine());

            Estacionamento estacionamento = new Estacionamento(precoInicial, precoPorHora);

            while (true)
            {
                Console.WriteLine("1. Cadastrar novo carro");
                Console.WriteLine("2. Listar carros");
                Console.WriteLine("3. Remover carro");
                Console.WriteLine("4. Sair");

                string opcaoUsuario = Console.ReadLine();

                if (String.Compare(opcaoUsuario, "1") == 0)
                {
                    Console.WriteLine("Digite a placa do veículo a ser cadastrado");
                    string placaDoNovoCarro = Console.ReadLine();
                    estacionamento.cadastrar(new CarroEstacionado(placaDoNovoCarro, DateTime.Now));
                }

                else if (String.Compare(opcaoUsuario, "2") == 0)
                {
                    estacionamento.listarCarrosEstacionados();
                }

                else if (String.Compare(opcaoUsuario, "3") == 0)
                {
                    Console.WriteLine("Digite a placa do veículo a ser removido");
                    string placaASeRemover = Console.ReadLine();
                    Console.WriteLine(estacionamento.remover(placaASeRemover));
                }

                else if (String.Compare(opcaoUsuario, "4") == 0) break;
            }
        }
    }
}