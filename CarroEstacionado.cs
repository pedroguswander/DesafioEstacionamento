using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesafioEstacionamento
{
    public class CarroEstacionado
    {

        public CarroEstacionado(string placa, DateTime dataDeCadastro)
        {
            this.placa = placa;
            this.dataDeCadastro = dataDeCadastro;
        }

        public CarroEstacionado(string placa)
        {
            this.placa = placa;
        }

        public string placa;
        private DateTime dataDeCadastro;

        public DateTime DataDeCadastro
        {
            get { return dataDeCadastro; }
            set { dataDeCadastro = value; }
        }

        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }

    }
}