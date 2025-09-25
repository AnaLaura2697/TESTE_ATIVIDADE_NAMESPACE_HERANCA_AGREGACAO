using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using veiculoSenai;
using carroSenai;

namespace motoSenai
{
    public class Moto : Veiculo
    {
        public int ano;
        public string marca;
        public double preco;
        public Carro carro;

        public void ExibirMoto()
        {
            Console.WriteLine($"Moto: Marca - {marca}, ano - {ano}, preco - {preco}");
            ExibirVeiculo();
            carro.ExibirCarro();
        }
    }
}
