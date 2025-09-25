using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using carroSenai;
using motoSenai;
using veiculoSenai;

namespace TESTE_ATIVIDADE_NAMESPACE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Carro carro = new Carro();
            //carro.marca = "Toyota";
            //carro.ano = 1937;
            //carro.preco = 29388.50;
            //carro.ExibirCarro();

            //Moto moto = new Moto();
            //moto.marca = "Yamaha";
            //moto.ano = 2010;
            //moto.preco = 10987.99;
            //moto.ExibirMoto();

            Veiculo veiculo = new Veiculo();

            Carro carro = new Carro();
            carro.marca = "Toyota";
            carro.ano = 1937;
            carro.preco = 29388.50;
            carro.quantidadePneu = 4;
            carro.potencia = 120;

            Moto moto = new Moto();
            moto.carro = carro;
            moto.marca = "Yamaha";
            moto.ano = 2010;
            moto.preco = 10987.99;
            moto.quantidadePneu = 2;
            moto.potencia = 100;
            moto.ExibirMoto();






        }
    }
}
