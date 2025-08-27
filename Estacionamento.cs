using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;
using System.IO;

namespace DesafioEstacionamento
{
    public class Estacionamento
    {
        private List<CarroEstacionado> carros = new List<CarroEstacionado>();
        public readonly int precoInicial;
        public readonly int precoPorHora;

        public Estacionamento(int precoInicial, int precoPorHora)
        {
            carros = new List<CarroEstacionado>();
            this.precoInicial = precoInicial;
            this.precoPorHora = precoPorHora;
        }

        public string cadastrar(CarroEstacionado novoCarro)
        {
            string caminhoBase = AppDomain.CurrentDomain.BaseDirectory;
            string caminhoCompleto = Path.Combine(caminhoBase, "data_de_entrada_dos_carros.txt");

            string registro = novoCarro.placa + " " + novoCarro.DataDeCadastro;
            File.AppendAllText(caminhoCompleto, registro + Environment.NewLine);

            carros.Add(novoCarro);
            return "carro adicionado com sucessso!";
        }

        public void listarCarrosEstacionados()
        {
            foreach (CarroEstacionado carro in carros)
            {
                Console.WriteLine(carro.placa);
            }
        }


        private DateTime retornarDataDeCadastro(string placa)
        {
            string caminhoBase = AppDomain.CurrentDomain.BaseDirectory;
            string caminhoCompleto = Path.Combine(caminhoBase, "data_de_entrada_dos_carros.txt");

            string[] linhas = File.ReadAllLines(caminhoCompleto);

            foreach (string linha in linhas)
            {
                string[] partes = linha.Split(' ');

                if (String.Compare(partes[0], placa) == 0) return DateTime.Parse(partes[1]);
            }

            return new DateTime(0, 0, 0);
        }

        private double calcularPagamento(DateTime dataDeCadastro, string placa)
        {
            TimeSpan diffHoras =  DateTime.Now.AddHours(5) - retornarDataDeCadastro(placa);
            return Math.Round(diffHoras.TotalHours * precoPorHora) + precoInicial;
        }

        public string remover(string placa)
        {
            foreach (CarroEstacionado carro in carros)
            {
                if (String.Compare(carro.Placa, placa) == 0) //refatorar
                {
                    carros.Remove(carro);
                    return carro.Placa + " removido com sucesso e vc pagou:" + calcularPagamento(carro.DataDeCadastro, carro.placa);
                }
            }

            return "não foi possivel encontrar o carro";
        }
    }
}