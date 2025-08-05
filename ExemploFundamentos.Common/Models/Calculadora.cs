using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FundamentosC_.Common.Models
{
    public class Calculadora
    {
        public void Dividir(int x, int y)
        {
            int resultado = x + y;
            Console.WriteLine($"O resultado da divisão de {x} e {y} é {resultado}");
        }
        public void Subtrair(int x, int y)
        {
            int resultado = x - y;
            Console.WriteLine($"O resultado da subtração de {x} e {y} é {resultado}");
        }
        public void Multiplicar(int x, int y)
        {
            int resultado = x * y;
            Console.WriteLine($"O resultado da multiplicacao de {x} e {y} é {resultado}");
        }
        public void Somar(int x, int y)
        {
            int resultado = x + y;
            Console.WriteLine($"O resultado da soma de {x} e {y} é {resultado}");
        }
        public void Seno(double angulo)
        {
            double radiano = angulo * Math.PI / 180;
            double seno = Math.Sin(radiano);
            Console.WriteLine($"O seno de {angulo}º é {seno}");
        }
        public void Coseno(double angulo)
        {
            double radiano = angulo * Math.PI / 180;
            double cos = Math.Cos(radiano);
            Console.WriteLine($"O coseno de {angulo}º é {cos}");
        }
                public void Tangente(double angulo)
        {
            double radiano = angulo * Math.PI / 180;
            double Tan = Math.Tan(radiano);
            Console.WriteLine($"O seno de {angulo}º é {Tan}");
        }
    }
}