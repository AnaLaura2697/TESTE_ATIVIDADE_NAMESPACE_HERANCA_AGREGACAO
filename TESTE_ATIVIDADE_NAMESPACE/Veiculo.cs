using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using motoSenai;

namespace veiculoSenai
{
    public class Veiculo
    {
        public int quantidadePneu;
        public int potencia;

        public void ExibirVeiculo()
        {
            Console.WriteLine($"Quntidade de Pneu - {quantidadePneu}, Potencia - {potencia}");
            
        }
    }
}
