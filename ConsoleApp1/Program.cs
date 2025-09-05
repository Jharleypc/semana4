using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carranza();
            Console.ReadKey();
        }
        static void Carranza()
        {
            string nombre, carrera;

            Console.Write("ingresa tu nombre: ");
            nombre = Console.ReadLine();

            Console.Write("ingresa tu carrera : ");
            carrera = Console.ReadLine();

            Console.WriteLine($"\n hola {nombre}, bienvenido al curso de {carrera}");
            

        }
    }
}
